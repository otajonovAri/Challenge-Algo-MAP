namespace ChallengeProblemSolution.LinkedList.ReOrderLinkedList;

public class ReorderListSolution
{
    public void ReorderList(ListNode head)
    {
        var list = new List<int>();

        var curr = head;

        while (curr != null)
        {
            list.Add(curr.val);
            curr = curr.next;
        }

        int left = 0;
        int right = list.Count - 1;

        curr = head;

        while (left <= right)
        {
            if (left == right)
            {
                curr.val = list[left];
                break;
            }

            curr.val = list[left++];
            curr = curr.next;

            curr.val = list[right--];
            curr = curr.next;
        }
    }
}
