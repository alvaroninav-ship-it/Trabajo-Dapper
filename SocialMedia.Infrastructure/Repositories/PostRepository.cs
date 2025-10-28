using Microsoft.EntityFrameworkCore;
using SocialMedia.Core.CustomEntities;
using SocialMedia.Core.Entities;
using SocialMedia.Core.Enum;
using SocialMedia.Core.Interfaces;
using SocialMedia.Infrastructure.Data;
using SocialMedia.Infrastructure.Queries;

namespace SocialMedia.Infrastructure.Repositories
{
    public class PostRepository : BaseRepository<Post>, IPostRepository
    {
        private readonly IDapperContext _dapper;
        //private readonly SocialMediaContext _context;
        public PostRepository(SocialMediaContext context, IDapperContext dapper) : base(context)
        {
            _dapper = dapper;
            //_context = context;
        }

        public async Task<IEnumerable<Post>> GetAllPostByUserAsync(int idUser)
        {
            var posts = await _entities.Where(x => x.UserId == idUser).ToListAsync();
            return posts;
        }


        public async Task<IEnumerable<Post>> GetAllPostDapperAsync(int limit = 10)
        {
            try
            {
                var sql = _dapper.Provider switch
                {
                    DatabaseProvider.SqlServer => PostQueries.PostQuerySqlServer,
                    DatabaseProvider.MySql => PostQueries.PostQueryMySQl,
                    _ => throw new NotSupportedException("Provider no soportado")
                };

                return await _dapper.QueryAsync<Post>(sql, new { Limit = limit });
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public async Task<IEnumerable<PostComentariosUsersResponse>> GetPostCommentUserAsync()
        {
            try
            {
                var sql = PostQueries.PostComentadosUsuariosActivos;

                return await _dapper.QueryAsync<PostComentariosUsersResponse>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public async Task<IEnumerable<UsersHasNeverCommentedResponse>> GetUsersHasNeverCommented()
        {
            try
            {
                var sql = PostQueries.UsersHasNeverCommented;

                return await _dapper.QueryAsync<UsersHasNeverCommentedResponse>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

         public async Task<IEnumerable<Comments3MonthAgoAndUsersOlder25Response>> Comments3MonthAgoAndUsersOlder25()
        { 
            try
            {
                var sql = PostQueries.Comments3MonthAgoAndUsersOlder25;

                return await _dapper.QueryAsync<Comments3MonthAgoAndUsersOlder25Response>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public async Task<IEnumerable<PostWithCommentsNotActivesResponse>> PostWithCommentsNotActives()
        {
            try
            {
                var sql = PostQueries.PostWithCommentsNotActives;

                return await _dapper.QueryAsync<PostWithCommentsNotActivesResponse>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public async Task<IEnumerable<UsersWhoCommentedDifferentPostResponse>> UsersWhoCommentedDiferentPost()
        {
            try
            {
                var sql = PostQueries.UsersWhoCommentedDiferentPost;

                return await _dapper.QueryAsync<UsersWhoCommentedDifferentPostResponse>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
        public async Task<IEnumerable<PostHaveCommentsByUnder18Response>> PostHaveCommentsByUnder18() 
        { 
            try
            {
                var sql = PostQueries.PostHaveCommentsByUnder18;

                return await _dapper.QueryAsync<PostHaveCommentsByUnder18Response>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }


        //public async Task<Post> GetPostAsync(int id)
        //{
        //    var post = await _context.Posts.FirstOrDefaultAsync(
        //        x => x.Id == id);
        //    return post;
        //}

        //public async Task InsertPostAsync(Post post)
        //{
        //    _context.Posts.Add(post);
        //    await _context.SaveChangesAsync();
        //}

        //public async Task UpdatePostAsync(Post post)
        //{
        //    _context.Posts.Update(post);
        //    await _context.SaveChangesAsync();
        //}

        //public async Task DeletePostAsync(Post post)
        //{
        //    _context.Posts.Remove(post);
        //    await _context.SaveChangesAsync();
        //}
    }
}
