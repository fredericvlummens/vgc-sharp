using DataAccess.Interfaces;

namespace DataAccess.Mock;

public class MockDaoRoot
    : IDaoRoot
{
    private readonly IBoardGameDao _boardGameDao = new MockBoardGameDao();
    private readonly IMemberDao _memberDao = new MockMemberDao();
    
    public IBoardGameDao GetBoardGameDao()
    {
        return _boardGameDao;
    }

    public IMemberDao GetMemberDao()
    {
        return _memberDao;
    }
}