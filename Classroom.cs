namespace knightmoves;

public class Classroom{

    public string FindMember(int memberIndex, string[] members){
        try
        {
            string message = members[memberIndex];
        } catch(IndexOutOfRangeException)
        {
            return "Member not found";
        }
        return members[memberIndex];
    }
}