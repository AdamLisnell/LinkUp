using Informatics.MauiKompisen.Models;
namespace Informatics.MauiKompisen.Interfaces;
public interface IFriendService
{
    Task<IEnumerable<Friend>> GetFriendsAsync();
    Task<Friend?> GetFriendByFriendIdAsync(int friendId);
    Task<Friend> SaveFriendAsync(Friend friend);
    Task<bool> DeleteFriendByFriendIdAsync(int friendId);
    Task<IEnumerable<Meeting>> GetFriendMeetingsOnDateAsync(int friendId, DateTime date);


}