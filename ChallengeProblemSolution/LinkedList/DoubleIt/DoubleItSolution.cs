using System.Numerics;

namespace ChallengeProblemSolution.LinkedList.DoubleIt;

public class DoubleItSolution
{
    public ListNode DoubleIt(ListNode head)
    {
        var numbers = double.Parse(GetNumberLong(head)) * 2;
        var dummy = new ListNode(0);
        var curr = dummy;

        foreach(var item in numbers.ToString())
        {
            curr.next = new ListNode(int.Parse(item.ToString()));
            curr = curr.next;
        }
        return dummy.next;
    }

    private static string GetNumberLong(ListNode head)
    {
        var curr = head;
        var str = "";
        while(curr != null)
        {
            str += curr.val.ToString();
            curr = curr.next;
        }

        return str;
    }
}
