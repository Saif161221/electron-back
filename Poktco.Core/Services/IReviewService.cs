using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Review;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services
{
    public interface IReviewService
    {
        Task<ApiResponse<int>> CreateReviewAsync(CreateReviewDto dto, string userId);
        Task<ApiResponse<bool>> UpdateReviewAsync(UpdateReviewDto dto, string userId);
        Task<ApiResponse<bool>> DeleteReviewAsync(int id, string userId);
        Task<ApiResponse<PaginatedResult<ReviewDto>>> GetAllProductReviewsAsync(QueryOptions options, int productId);
        Task<ApiResponse<ReviewDto>> GetReviewByIdAsync(int id, string userId);
        Task<ApiResponse<PaginatedResult<ReviewDto>>> GetUserReviewsAsync(string userId, QueryOptions options);

    }
}
