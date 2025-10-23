namespace DataAccess.Interfaces;

public interface IDaoRoot
{
    IBoardGameDao GetBoardGameDao();
    IMemberDao GetMemberDao();
}