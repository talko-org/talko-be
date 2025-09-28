using BusinessObject.Models;

namespace TalkoAPI.Services {
    public interface IJwtService {
        public string GenerateToken(User user);
    }
}
