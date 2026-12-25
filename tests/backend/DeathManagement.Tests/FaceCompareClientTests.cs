using System.Text.Json.Nodes;
using DeathManagement.API.DTOs.Ai;
using DeathManagement.API.Services;
using Xunit;

namespace DeathManagement.Tests;

public class FaceCompareClientTests
{
    [Fact]
    public void ParseFaceCompareResponse_FullTask154Payload_MapsAllAdvisoryAndAlignmentFields()
    {
        var json = JsonNode.Parse("""
            {
              "success": true,
              "request_id": "440e17315f484c17",
              "data": {
                "similarity_score": 69.28,
                "cosine_similarity": 0.692753,
                "euclidean_distance": 0.783896,
                "is_match": false,
                "confidence": 0.6928,
                "match_level": "CoKhaNang",
                "recommended_cosine_threshold": 0.50,
                "face_detected_a": true,
                "face_detected_b": true,
                "aligned_a": true,
                "aligned_b": true,
                "embedding_dim": 512,
                "model_name": "insightface/buffalo_l/w600k_r50",
                "is_advisory_only": true,
                "advisory_label": "CHỈ MANG TÍNH GỢI Ý THAM KHẢO",
                "disclaimer": "Cần xác minh bởi cán bộ thẩm tra và chuẩn DVI.",
                "warnings": ["Ảnh đầu vào có độ phân giải thấp."]
              }
            }
            """)!;

        var result = AiResultClient.ParseFaceCompareResponse(json);

        Assert.Equal(69.28, result.SimilarityScore);
        Assert.Equal(0.692753, result.CosineSimilarity);
        Assert.Equal(0.783896, result.EuclideanDistance);
        Assert.False(result.IsMatch);
        Assert.Equal("CoKhaNang", result.MatchLevel);
        Assert.Equal(0.50, result.RecommendedCosineThreshold);
        Assert.True(result.FaceDetectedA);
        Assert.True(result.FaceDetectedB);
        Assert.True(result.AlignedA);
        Assert.True(result.AlignedB);
        Assert.Equal(512, result.EmbeddingDim);
        Assert.Equal("insightface/buffalo_l/w600k_r50", result.ModelName);
        Assert.True(result.IsAdvisoryOnly);
        Assert.Equal("CHỈ MANG TÍNH GỢI Ý THAM KHẢO", result.AdvisoryLabel);
        Assert.Equal("Cần xác minh bởi cán bộ thẩm tra và chuẩn DVI.", result.Disclaimer);
        Assert.Single(result.Warnings);
        Assert.Equal("Ảnh đầu vào có độ phân giải thấp.", result.Warnings[0]);
    }

    [Fact]
    public void ParseFaceCompareResponse_LegacyPayloadWithoutAdvisoryFields_AppliesSafeDefaults()
    {
        var json = JsonNode.Parse("""
            {
              "data": {
                "similarity_score": 43.63,
                "cosine_similarity": 0.436262,
                "euclidean_distance": 1.061827,
                "is_match": false,
                "confidence": 0.4363,
                "match_level": "Thap",
                "face_detected_a": true,
                "face_detected_b": true,
                "embedding_dim": 512,
                "model_name": "insightface/buffalo_l/w600k_r50"
              }
            }
            """)!;

        var result = AiResultClient.ParseFaceCompareResponse(json);

        Assert.Equal(0.50, result.RecommendedCosineThreshold);
        Assert.False(result.AlignedA);
        Assert.False(result.AlignedB);
        Assert.True(result.IsAdvisoryOnly);
        Assert.Equal(FaceCompareResultDto.DefaultAdvisoryLabel, result.AdvisoryLabel);
        Assert.Equal(FaceCompareResultDto.DefaultDisclaimer, result.Disclaimer);
        Assert.Empty(result.Warnings);
    }
}
