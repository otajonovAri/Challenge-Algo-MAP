namespace ChallengeProblemSolution.LinkedList.DeleteMiddle;

public class DeleteMiddleSolution
{
    public ListNode DeleteMiddle(ListNode head)
    {
        var list = ConverterListNode(head);
        int middList = list.Count() / 2;
        var dummy = new ListNode(0);
        var curr = dummy;

        for(int i = 0; i < list.Count(); i++)
        {
            if(i != middList)
            {
                curr.next = new ListNode(list[i]);
                curr = curr.next;
            }
        }

        return dummy.next;
    }

    private static List<int> ConverterListNode(ListNode head)
    {
        var list = new List<int>();
        var curr = head;

        while(curr != null)
        {
            list.Add(curr.val);
            curr = curr.next;
        }

        return list;
    }
}
