using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Choose one mini system:");
        Console.WriteLine("1 - Online Store Order");
        Console.WriteLine("2 - Cinema Ticket");
        Console.WriteLine("3 - Gym Membership");
        Console.Write("Enter your choice (1, 2, or 3): ");

        int choice = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine();

        if (choice == 1)
        {
            Console.Write("Enter product name: ");
            string productName = Console.ReadLine();

            Console.Write("Enter quantity: ");
            int quantity = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter price per item: ");
            double pricePerItem = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter discount percentage: ");
            double discountPercentage = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter delivery distance in km: ");
            double deliveryDistance = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter first letter of payment method: ");
            char paymentMethodLetter = Convert.ToChar(Console.ReadLine());

            Console.Write("Is express delivery (true/false): ");
            bool isExpressDelivery = Convert.ToBoolean(Console.ReadLine());

            double totalPrice = quantity * pricePerItem;
            double discountAmount = totalPrice * discountPercentage / 100;
            double finalPrice = totalPrice - discountAmount;

            Console.WriteLine("\n--- Online Store Order ---");
            Console.WriteLine("Product Name: " + productName);
            Console.WriteLine("Quantity: " + quantity);
            Console.WriteLine("Price per Item: " + pricePerItem);
            Console.WriteLine("Discount Percentage: " + discountPercentage);
            Console.WriteLine("Delivery Distance: " + deliveryDistance);
            Console.WriteLine("Payment Method Letter: " + paymentMethodLetter);
            Console.WriteLine("Is Express Delivery: " + isExpressDelivery);

            Console.WriteLine("Data type of productName: " + productName.GetType());
            Console.WriteLine("Data type of quantity: " + quantity.GetType());
            Console.WriteLine("Data type of isExpressDelivery: " + isExpressDelivery.GetType());

            Console.WriteLine("Total Price: " + totalPrice);
            Console.WriteLine("Discount Amount: " + discountAmount);
            Console.WriteLine("Final Price after Discount: " + finalPrice);
        }
        else if (choice == 2)
        {
            Console.Write("Enter movie title: ");
            string movieTitle = Console.ReadLine();

            Console.Write("Enter number of tickets: ");
            int numberOfTickets = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter price per ticket: ");
            double pricePerTicket = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter duration of movie in hours: ");
            double durationHours = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter screen number: ");
            int screenNumber = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter first letter of seat row: ");
            char seatRowLetter = Convert.ToChar(Console.ReadLine());

            Console.Write("Is 3D movie (true/false): ");
            bool is3DMovie = Convert.ToBoolean(Console.ReadLine());

            double totalTicketCost = numberOfTickets * pricePerTicket;
            double costPerHour = totalTicketCost / durationHours;

            Console.WriteLine("\n--- Cinema Ticket ---");
            Console.WriteLine("Movie Title: " + movieTitle);
            Console.WriteLine("Number of Tickets: " + numberOfTickets);
            Console.WriteLine("Price per Ticket: " + pricePerTicket);
            Console.WriteLine("Duration of Movie: " + durationHours);
            Console.WriteLine("Screen Number: " + screenNumber);
            Console.WriteLine("Seat Row Letter: " + seatRowLetter);
            Console.WriteLine("Is 3D Movie: " + is3DMovie);

            Console.WriteLine("Data type of movieTitle: " + movieTitle.GetType());
            Console.WriteLine("Data type of screenNumber: " + screenNumber.GetType());
            Console.WriteLine("Data type of is3DMovie: " + is3DMovie.GetType());

            Console.WriteLine("Total Ticket Cost: " + totalTicketCost);
            Console.WriteLine("Cost per Hour of Movie: " + costPerHour);
        }
        else if (choice == 3)
        {
            Console.Write("Enter membership type: ");
            string membershipType = Console.ReadLine();

            Console.Write("Enter number of months: ");
            int numberOfMonths = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter monthly fee: ");
            double monthlyFee = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter personal trainer fee: ");
            double personalTrainerFee = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter height in meters: ");
            double heightInMeters = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter first letter of trainer name: ");
            char trainerNameLetter = Convert.ToChar(Console.ReadLine());

            Console.Write("Is premium access (true/false): ");
            bool isPremiumAccess = Convert.ToBoolean(Console.ReadLine());

            double totalMembershipCost = numberOfMonths * monthlyFee;
            double totalCostWithTrainer = totalMembershipCost + personalTrainerFee;

            Console.WriteLine("\n--- Gym Membership ---");
            Console.WriteLine("Membership Type: " + membershipType);
            Console.WriteLine("Number of Months: " + numberOfMonths);
            Console.WriteLine("Monthly Fee: " + monthlyFee);
            Console.WriteLine("Personal Trainer Fee: " + personalTrainerFee);
            Console.WriteLine("Height in Meters: " + heightInMeters);
            Console.WriteLine("Trainer Name Letter: " + trainerNameLetter);
            Console.WriteLine("Is Premium Access: " + isPremiumAccess);

            Console.WriteLine("Data type of membershipType: " + membershipType.GetType());
            Console.WriteLine("Data type of numberOfMonths: " + numberOfMonths.GetType());
            Console.WriteLine("Data type of isPremiumAccess: " + isPremiumAccess.GetType());

            Console.WriteLine("Total Membership Cost: " + totalMembershipCost);
            Console.WriteLine("Total Cost including Trainer Fee: " + totalCostWithTrainer);
        }
        else
        {
            Console.WriteLine("Invalid choice. Please run the program again.");
        }
    }
}