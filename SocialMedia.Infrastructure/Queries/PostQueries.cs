using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMedia.Infrastructure.Queries
{
    public static class PostQueries
    {
        public static string PostQuerySqlServer = @"
                        select Id, UserId, Date, Description, Imagen 
                        from post 
                        order by Date desc
                        OFFSET 0 ROWS FETCH NEXT @Limit ROWS ONLY;";
        public static string PostQueryMySQl = @"
                        select Id, UserId, Date, Description, Imagen 
                        from post 
                        order by Date desc
                        LIMIT @Limit
                    ";
        public static string PostComentadosUsuariosActivos = @"
                        SELECT 
                        p.Id AS PostId,
                        p.Description,
                        COUNT(c.Id) AS TotalComentarios
                    FROM Post p
                    JOIN Comment c ON p.Id = c.PostId
                    JOIN User u ON c.UserId = u.Id
                    WHERE u.IsActive = 1        
                    GROUP BY p.Id, p.Description
                    HAVING COUNT(c.Id) > 2
                    ORDER BY TotalComentarios DESC;            
                    ";

        public static string UsersHasNeverCommented = @"
                     SELECT u.FirstName, u.LastName, u.Email
                     FROM UserReal u
                     WHERE u.Id NOT IN (
                     SELECT c.UserId
                     FROM Comment c
                     );
                     ";

        public static string Comments3MonthAgoAndUsersOlder25 = @"SELECT c.id, c.Description, u.FirstName, u.LastName, DATEDIFF(YEAR, u.DateOfBirth, GETDATE()) as Edad
                     from UserReal u inner join Comment c on c.UserId=u.Id
                      where DATEDIFF(YEAR, u.DateOfBirth, GETDATE())>25 and DateDiff(Month,c.Date,GetDate())>3;
                     ";

        public static string PostWithCommentsNotActives = @"select distinct p.id, p.description, p.date
                     from Post p inner join Comment c on p.id=c.PostId
                     where c.IsActive=0;
                     ";

        public static string UsersWhoCommentedDiferentPost = @"
                     select distinct u.FirstName, u.LastName, count(Distinct p.UserId) as cantidadUsuariosDiferentes
                     from UserReal u inner join Comment c on u.Id=c.UserId
                     inner join Post p on p.Id=c.PostId
                     group by u.FirstName, u.LastName
                     having count(Distinct p.UserId)>3;
                     ";

        public static string PostHaveCommentsByUnder18 = @"select p.id, p.description, count(c.id) as CantidadComentariosMenores
                    from Post p inner join UserReal u on p.UserId=u.Id 
                    inner join Comment c on p.Id=c.PostId
                    where DATEDIFF(YEAR, u.DateOfBirth, GETDATE())<18
                    group by p.id, p.description 
                    having count(c.id)>0;";

    }
}
