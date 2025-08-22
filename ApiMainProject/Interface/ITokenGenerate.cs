using ApiMainProject.Models;

namespace ApiMainProject.Interface
{
    public interface ITokenGenerate
{
        public string GenerateToken(User user );
    }
}
