using SocialMedia.Core.CustomEntities;
using SocialMedia.Core.Entities;
using SocialMedia.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMedia.Core.Interfaces
{
    public interface IPostService
    {
        Task<IEnumerable<Post>> GetAllPostAsync(PostQueryFilter postQueryFilter);
        Task<IEnumerable<Post>> GetAllPostDapperAsync();
        Task<IEnumerable<PostComentariosUsersResponse>> GetPostCommentUserAsync();

        Task<IEnumerable<UsersHasNeverCommentedResponse>> GetUsersHasNeverCommented();


        Task<IEnumerable<Comments3MonthAgoAndUsersOlder25Response>> Comments3MonthAgoAndUsersOlder25();


        Task<IEnumerable<PostWithCommentsNotActivesResponse>> PostWithCommentsNotActives();


        Task<IEnumerable<UsersWhoCommentedDifferentPostResponse>> UsersWhoCommentedDiferentPost();


        Task<IEnumerable<PostHaveCommentsByUnder18Response>> PostHaveCommentsByUnder18();
        Task<Post> GetPostAsync(int id);
        Task InsertPostAsync(Post post);
        Task UpdatePostAsync(Post post);
        Task DeletePostAsync(int id);
    }
}
