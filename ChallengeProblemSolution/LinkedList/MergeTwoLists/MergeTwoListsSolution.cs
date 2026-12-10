namespace ChallengeProblemSolution.LinkedList.MergeTwoLists;

public class MergeTwoListsSolution
{
    public ListNode MergeTwoLists(ListNode list1, ListNode list2)
    {
        var list = new List<int>();
        GetConverterListNode(list1, list);
        GetConverterListNode(list2, list);
        var dummy = new ListNode(0);
        var curr = dummy;

        list.Sort(); // adding list1 

        foreach(var item in list)
        {
            curr.next = new ListNode(item);
            curr = curr.next;
        }

        return dummy.next;
    }

    private static void GetConverterListNode(ListNode head , List<int> list)
    {
        var curr = head;
        while(curr != null)
        {
            list.Add(curr.val);
            curr = curr.next;
        }
    }
}
