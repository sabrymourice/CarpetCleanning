int smallPrice = 25;
int large = 35;
double tax = 6 / 100.0;

// get input from user 
Console.WriteLine("please insert how many small carpet");
int smallAcount = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("please insert how many large carpet");
int largeAcount = Convert.ToInt32(Console.ReadLine());

// price for carpets cleanning 
Console.WriteLine(" price of small carpet: $ 25");
Console.WriteLine(" price of large carpet: $ 35");

// calculate the total price 

// total price for small carpets 
int totalsmallprice = smallPrice * smallAcount;
Console.WriteLine($"total price for small carpets is : {totalsmallprice} ");

// ttal price for large carpets 
int totallargeprice = largeAcount * large;
Console.WriteLine($"total price for large carpets is : {totallargeprice}  ");

// total price befor tax 
int total = totalsmallprice + totallargeprice;
Console.WriteLine($" the total cost  is : {total}");

// tax
double totaltax = total * tax;
Console.WriteLine($" tax : {totaltax}");
// total price after tax    
double totalaftertax = total + totaltax; 
Console.WriteLine( $"total estimated after tax  : {totalaftertax} " );

Console.WriteLine(" this estimate is valid for 30 days ");





