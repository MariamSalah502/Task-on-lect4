
using System.Collections.Generic;

List<int> nums = new List<int> {1,2,3};



#region List Operations 
Console.WriteLine("choose  one character from this list [P,A,M,S,L,Q], " +
    "Knowing that\r\n" +
    "P - Print numbers\r\n" +
    "A - Add a number\r\n" +
    "M - Display mean of the numbers\r\n" +
    "S - Display the smallest number\r\n" +
    "L - Display the largest number\r\n" +
    "Q - Quit");

char answer = Convert.ToChar(Console.ReadLine().ToUpper());
bool validData = false;
bool valid = false;

while (!validData)
{
    switch (answer)
    {
        case 'P':
            if (nums.Count == 0)
            {
                Console.WriteLine("[] - the list is empty");
            }
            else
            {
                Console.Write("[ ");
                for (int i = 0; i < nums.Count; i++)
                {
                    Console.Write($"{nums[i]} ");
                }
                Console.WriteLine("]");
                validData = true;
            }
            break;

        case 'A':
            Console.Write("Add number to the list: ");
            int added_num = Convert.ToInt32(Console.ReadLine());
            if (!valid)
            {
                for (int i = 0; i < nums.Count; i++)
                {
                    if (nums[i] == added_num)
                    {
                        Console.WriteLine("number already exists.");
                    }
                }
                valid = true;
            }
            else
            {
                nums.Add(added_num);
                Console.WriteLine($"{added_num} added.");
                validData = true;
                valid = true;
            }
            break;

        case 'M':
            if (nums.Count == 0)
            {
                Console.WriteLine("Unable to calculate the mean - no data");
            }
            else
            {
                int sum = 0;
                for (int i = 0; i < nums.Count; i++)
                {
                    sum += nums[i];
                }
                Console.WriteLine($"AVG: {sum / nums.Count}");
            }
            validData = true;
            break;

        case 'S':
            if (nums.Count == 0)
            {
                Console.WriteLine("Unable to determine the smallest number - list is empty");
            }
            else
            {
                int smallest = nums[0];
                for (int i = 0; i < nums.Count; i++)
                {
                    if (nums[i] < smallest)
                    {
                        smallest = nums[i];
                    }
                }
                Console.WriteLine($"the smallest number is {smallest}");
            }
            validData = true;
            break;

        case 'L':
            
            if (nums.Count == 0)
            {
                Console.WriteLine("Unable to determine the largest number - list is empty");
            }
            else
            {
                int largest = nums[0];
                for (int i = 0; i < nums.Count; i++)
                {
                    if (nums[i] > largest)
                    {
                        largest = nums[i];
                    }
                }
                Console.WriteLine($"the largest number is {largest}");
            }
            validData = true;
            break;

        case 'Q':
            Console.WriteLine("GoodBye!");
            validData = true;
            break;

        default:
            Console.WriteLine("Unknown selection, please try again!");
            validData = true;
            break;
    }
}
#endregion

#region find index of a number 

Console.Write("enter a number to find its index:");
int number = Convert.ToInt32(Console.ReadLine());
int index = 0;
for (int i = 0; i < nums.Count; i++)
{
    if (number == nums[i])
    {
        index = i;
    }
}
Console.WriteLine($"index of the number {number}: {index}");

#endregion

#region clear list
nums.Clear();

//or 
nums = [];
#endregion

#region swapping

Console.Write("enter the first value:");
int value1 = Convert.ToInt32(Console.ReadLine());
Console.Write("enter the other value:");
int value2 = Convert.ToInt32(Console.ReadLine());

int n = 0;
int founded = 0;
int index1 = 0;
int index2 = 0;
while (true)
{
    if (value1 == nums[n])
    {
        founded++;
        index1 = n;
    }

    else if (value2 == nums[n])
    {
        index2 = n;
        founded++;
    }

    if (founded == 2)
    {
        int temp = nums[index1];
        nums[index1] = nums[index2];
        nums[index2] = temp;
        break;
    }
    if (n == nums.Count - 1)
    {
        Console.WriteLine("invalid data!");
        break;
    }
    n++;
}
#endregion

