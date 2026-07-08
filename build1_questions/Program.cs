using System;

namespace build1_questions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ==========================================
            // Comprehensive Execution & Test Validation Harness
            // ==========================================

            Console.WriteLine("--- Testing build1 Methods ---");

            Node<int> original = buildListFromArrForword(new int[] { 1, 2, 3, 4 });
            Console.WriteLine($"Original List: {original}");

            // 1. Test CopyList
            Node<int> copied = CopyList(original);
            Console.WriteLine($"1. CopyList: {copied}"); // Expected: 1->2->3->4

            // 2. Test EvensOnly
            Node<int> mixed = buildListFromArrForword(new int[] { 5, 2, 8, 3, 10, 7 });
            Node<int> evens = EvensOnly(mixed);
            Console.WriteLine($"2. EvensOnly: {evens}"); // Expected: 2->8->10

            // 3. Test BuildListUptoN
            Console.WriteLine("\n3. Testing BuildListUptoN(int n):");
            Console.WriteLine($"   BuildListUptoN(5): {BuildListUptoN(5)}"); // Expected: 0->1->2->3->4->5
            Console.WriteLine($"   BuildListUptoN(0): {BuildListUptoN(0)}"); // Expected: 0

            // 4. Test BuildListFromNumber
            Node<int> fromNum = BuildListFromNumber(123);
            Console.WriteLine($"\n4. BuildListFromNumber: {fromNum}"); // Expected: 3->2->1

            // 5. Test buildReverseList
            Node<int> reversed = buildReverseList(original);
            Console.WriteLine($"5. buildReverseList: {reversed}"); // Expected: 4->3->2->1
        }

        // Creates a completely new independent duplicate chain of the given list
        // param : Node<int>
        // return : Node<int>
        // example: param: ->1->2->3->4, return: ->1->2->3->4
        public static Node<int> CopyList(Node<int> lst)
        {
            return null;
        }

        // Extracts and constructs a new list containing only the even integers
        // param : Node<int>
        // return : Node<int>
        // example: param: ->5->2->8->3->10->7, return: ->2->8->10
        public static Node<int> EvensOnly(Node<int> lst)
        {
            return null;
        }

        // return a list 0,1...,n
        // e.g - for 5, return ->0->1->2->3->4->5
        // if n is negative, return null
        // use dummy head
        // param : int
        // return : Node<int>
        public static Node<int> BuildListUptoN(int n)
        {
            return null;
        }

        // שאלה 7: בניית רשימה מקושרת מהספרות של מספר
        // הפעולה צריכה לעבור על הספרות של המספר אחת אחת ולבנות את הרשימה
        // 123 ==> return : ->3,2,1
        // param : int
        // return : Node<int>
        public static Node<int> BuildListFromNumber(int number)
        {
            return null;
        }

        // build list from 1st element to last
        // param : int[]
        // return : Node<int>
        // example: {1,2,3,4} return : ->1->2->3->4
        public static Node<int> buildListFromArrForword(int[] arr)
        {
            return null;
        }

        // build list from last element to first
        // param : Node<int>
        // return : Node<int>
        // example: ->1,2,3,4,5 return : ->5,4,3,2,1
        public static Node<int> buildReverseList(Node<int> lst)
        {
            return null;
        }
    }
}