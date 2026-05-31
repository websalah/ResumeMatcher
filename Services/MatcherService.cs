using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace Services
{
    public class MatcherService : IMatcherService
    {
        private readonly IResumeParserService _resumeParserService;
        private readonly ITextPreprocessorService _textPreprocessorService;
        private readonly ISemanticEmbeddingService _semanticEmbeddingService;

        public MatcherService(IResumeParserService resumeParserService, ITextPreprocessorService textPreprocessorService, ISemanticEmbeddingService semanticEmbeddingService)
        {
            _resumeParserService = resumeParserService;
            _textPreprocessorService = textPreprocessorService;
            _semanticEmbeddingService = semanticEmbeddingService;
        }

        public MatchResultResponse Match(Stream resumeStream, string? fileName, string? jobDescriptionText)
        {
            if (resumeStream == null) throw new ArgumentNullException(nameof(resumeStream));
            if (string.IsNullOrWhiteSpace(fileName)) throw new ArgumentException("File name can't be blank");
            if (string.IsNullOrWhiteSpace(jobDescriptionText)) throw new ArgumentException("Job description can't be blank");

            FileTypeOptions fileType = GetFileType(fileName);
            string resumeText = _resumeParserService.ExtractText(resumeStream, fileType);

            // Preprocess to get words for the keyword table (Hybrid Approach)
            List<string> resumeTokens = _textPreprocessorService.Preprocess(resumeText);
            List<string> jobTokens = _textPreprocessorService.Preprocess(jobDescriptionText);

            var resumeTerms = new HashSet<string>(resumeTokens.Distinct());
            var jobTerms = new HashSet<string>(jobTokens.Distinct()).ToList();

            // 1. Overall Semantic Score
            float[] resumeVector = _semanticEmbeddingService.GenerateEmbedding(resumeText);
            float[] jobVector = _semanticEmbeddingService.GenerateEmbedding(jobDescriptionText);
            double similarity = _semanticEmbeddingService.CosineSimilarity(resumeVector, jobVector);

            // Normalize negative scores to 0 for display
            similarity = Math.Max(0, similarity);

            // 2. Hybrid Keyword Matching
            // Generate embeddings for all job keywords in batch for performance
            float[][] keywordVectors = _semanticEmbeddingService.GenerateEmbeddings(jobTerms.ToArray());

            List<KeywordDetail> keywordDetails = new List<KeywordDetail>();
            
            for (int i = 0; i < jobTerms.Count; i++)
            {
                string term = jobTerms[i];
                float[] termVector = keywordVectors[i];

                // Semantic similarity of the keyword against the entire job description context (to rank importance)
                double jobRelevance = _semanticEmbeddingService.CosineSimilarity(termVector, jobVector);
                
                // Semantic similarity of the keyword against the entire resume context
                double resumeRelevance = _semanticEmbeddingService.CosineSimilarity(termVector, resumeVector);

                // Hybrid Match Logic:
                // It's a match if the exact word is present OR if the semantic relevance to the resume is sufficiently high.
                // Because a single word vs entire document naturally has a lower cosine score, we use a threshold like 0.20
                bool exactMatch = resumeTerms.Contains(term);
                bool semanticMatch = resumeRelevance > 0.20;
                bool isMatching = exactMatch || semanticMatch;

                keywordDetails.Add(new KeywordDetail
                {
                    Keyword = term,
                    JobDescriptionScore = Math.Max(0, Math.Round(jobRelevance, 4)),
                    ResumeScore = Math.Max(0, Math.Round(resumeRelevance, 4)),
                    IsMatching = isMatching
                });
            }

            // Order keywords by importance (JobDescriptionScore)
            keywordDetails = keywordDetails.OrderByDescending(k => k.JobDescriptionScore).ToList();

            List<string> matchingKeywords = keywordDetails.Where(k => k.IsMatching).Select(k => k.Keyword!).ToList();
            List<string> missingKeywords = keywordDetails.Where(k => !k.IsMatching).Select(k => k.Keyword!).ToList();

            return new MatchResultResponse()
            {
                SimilarityScore = Math.Round(similarity, 4),
                SimilarityPercentage = $"{Math.Round(similarity * 100, 1)}%",
                MatchingKeywords = matchingKeywords,
                MissingKeywords = missingKeywords,
                KeywordDetails = keywordDetails,
                ResumeFileName = fileName,
                ResumeWordCount = resumeTokens.Count,
                JobDescriptionWordCount = jobTokens.Count,
                AnalyzedAt = DateTime.Now
            };
        }

        private FileTypeOptions GetFileType(string fileName)
        {
            string extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension switch
            {
                ".pdf" => FileTypeOptions.Pdf,
                ".docx" => FileTypeOptions.Docx,
                _ => throw new ArgumentException($"Unsupported file type: {extension}. Only .pdf and .docx files are accepted.")
            };
        }
    }
}
