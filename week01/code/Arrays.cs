public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.  For 
    /// example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.  Assume that length is a positive
    /// integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    public static double[] MultiplesOf(double number, int length)
    {
        // Make an empty array that has exactly the number of slots needed
        // Then loop from 0 up to length -1
        // For each index, calculate (index + 1) * number
        // Store the value in the array and return the array.
        //------------------------------------------------------------------
        // Make an empty array that has exactly the number of slots needed
        double[] multiples = new double[length];
        // Then loop from 0 up to length -1
        for (int i = 0; i < length; i++)
        // For each index, calculate (index + 1) * number
        {
            multiples[i] = (i + 1) * number;
        }
        // return the array
        return multiples;
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.  For example, if the data is 
    /// List<int>{1, 2, 3, 4, 5, 6, 7, 8, 9} and an amount is 3 then the list after the function runs should be 
    /// List<int>{7, 8, 9, 1, 2, 3, 4, 5, 6}.  The value of amount will be in the range of 1 to data.Count, inclusive.
    ///
    /// Because a list is dynamic, this function will modify the existing data list rather than returning a new list.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // Figure out how many items will move to the front.
        // That will be the last 'amount' items in the list.
        // Use GetRange to copy those last 'amount' items.
        // Then remove those last 'amount' items from the list.
        // Insert the copied items at the front of the list.
        //------------------------------------------------------------------
        // Use GetRange to copy those last 'amount' items.
        List<int> endItems = data.GetRange(data.Count - amount, amount);
        // Then remove those last 'amount' items from the list.
        data.RemoveRange(data.Count - amount, amount);
        // Insert the copied items at the front of the list.
        data.InsertRange(0, endItems);

    }
}
