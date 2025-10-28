using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.Api.Responses;
using SocialMedia.Core.CustomEntities;
using SocialMedia.Core.Interfaces;
using SocialMedia.Infrastructure.Validators;

namespace SocialMedia.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QueryController : ControllerBase
    {
        private readonly IPostService _postService;
        private readonly IMapper _mapper;
        private readonly IValidationService _validationService;
        public QueryController(IPostService postService,
            IMapper mapper,
            IValidationService validationService)
        {
            _postService = postService;
            _mapper = mapper;
            _validationService = validationService;
        }


        [HttpGet("dapper/1")]
        public async Task<IActionResult> Comments3MonthAgoAndUsersOlder25()
        {
            var posts = await _postService.Comments3MonthAgoAndUsersOlder25();


            var response = new ApiResponse<IEnumerable<Comments3MonthAgoAndUsersOlder25Response>>(posts);

            return Ok(response);
        }

        [HttpGet("dapper/2")]
        public async Task<IActionResult> GetUsersHasNeverCommented()
        {
            var posts = await _postService.GetUsersHasNeverCommented();


            var response = new ApiResponse<IEnumerable<UsersHasNeverCommentedResponse>>(posts);

            return Ok(response);
        }

        [HttpGet("dapper/3")]
        public async Task<IActionResult> PostHaveCommentsByUnder18()
        {
            var posts = await _postService.PostHaveCommentsByUnder18();


            var response = new ApiResponse<IEnumerable<PostHaveCommentsByUnder18Response>>(posts);

            return Ok(response);
        }


        [HttpGet("dapper/4")]
        public async Task<IActionResult> PostWithCommentsNotActives()
        {
            var posts = await _postService.PostWithCommentsNotActives();


            var response = new ApiResponse<IEnumerable<PostWithCommentsNotActivesResponse>>(posts);

            return Ok(response);
        }


        [HttpGet("dapper/5")]
        public async Task<IActionResult> UsersWhoCommentedDiferentPost()
        {
            var posts = await _postService.UsersWhoCommentedDiferentPost();


            var response = new ApiResponse<IEnumerable<UsersWhoCommentedDifferentPostResponse>>(posts);

            return Ok(response);
        }


    }
}