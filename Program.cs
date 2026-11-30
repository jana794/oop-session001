using System;

public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

  
    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

  
    public string GetFullAddress()
    {
        return BuildingNumber + " " + Street + ", " + City;
    }
}

public struct Shipment
{
  
    private string trackingCode;
    private string description;
    private double weight;
    private decimal deliveryFee;

   
    public string TrackingCode
    {
        get { return trackingCode; }
        private set { trackingCode = value; }
    }


    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }

    public double Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)
                weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        private set
        {
            if (value > 0)
                deliveryFee = value;
        }
    }

    
    public DeliveryAddress Destination { get; set; }


    public decimal EstimatedCost
    {
        get { return DeliveryFee + (decimal)(Weight * 5); }
    }

    public Shipment(string trackingCode)
        : this(
            trackingCode,
            "Unknown",
            1,
            50,
            new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

   
    public Shipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ArgumentException("TrackingCode cannot be empty.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty.");

        if (weight <= 0)
            throw new ArgumentException("Weight must be greater than zero.");

        if (deliveryFee <= 0)
            throw new ArgumentException("DeliveryFee must be greater than zero.");

       
        this = default;

        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    
    public void PrintShipment()
    {
        Console.WriteLine("Tracking Code: " + TrackingCode);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Weight: " + Weight + " KG");
        Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
        Console.WriteLine("Destination: " + Destination.GetFullAddress());
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
    }
}

public struct DeliveryCenter
{

    private Shipment[] shipments;
    private int count;

    public DeliveryCenter()
    {
        shipments = new Shipment[10];
        count = 0;
    }


    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < count)
                return shipments[index];

            return default;
        }
        set
        {
            if (index >= 0 && index < count)
                shipments[index] = value;
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                    return shipments[i];
            }

            return default;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (count < shipments.Length)
        {
            shipments[count] = shipment;
            count++;
            return true;
        }

        return false;
    }
}

class Program
{

    static string ReadRequiredText(string message)
    {
        string input;

        do
        {
            Console.Write(message);
            input = Console.ReadLine();
        }
        while (string.IsNullOrWhiteSpace(input));

        return input;
    }


    static double ReadPositiveDouble(string message)
    {
        double value;

        while (true)
        {
            Console.Write(message);

            if (double.TryParse(Console.ReadLine(), out value) && value > 0)
                return value;

            Console.WriteLine("Enter a valid positive number.");
        }
    }


    static decimal ReadPositiveDecimal(string message)
    {
        decimal value;

        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(Console.ReadLine(), out value) && value > 0)
                return value;

            Console.WriteLine("Enter a valid positive number.");
        }
    }

    
    static int ReadBuildingNumber(string message)
    {
        int value;

        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out value) && value >= 0)
                return value;

            Console.WriteLine("Enter a valid building number.");
        }
    }

    // Reads the user's data and creates one Shipment.
    static Shipment ReadShipment(int number)
    {
        Console.WriteLine("\nEnter Shipment " + number + " Data");

        string trackingCode = ReadRequiredText("Tracking Code: ");
        string description = ReadRequiredText("Description: ");
        double weight = ReadPositiveDouble("Weight: ");
        decimal deliveryFee = ReadPositiveDecimal("Delivery Fee: ");

        string city = ReadRequiredText("City: ");
        string street = ReadRequiredText("Street: ");
        int buildingNumber = ReadBuildingNumber("Building Number: ");

        DeliveryAddress address =
            new DeliveryAddress(city, street, buildingNumber);

        return new Shipment(
            trackingCode,
            description,
            weight,
            deliveryFee,
            address);
    }

    static void Main()
    {
        // Create a delivery center and read data for three shipments.
        DeliveryCenter center = new DeliveryCenter();

        for (int i = 1; i <= 3; i++)
        {
            Shipment shipment = ReadShipment(i);

            if (center.AddShipment(shipment))
                Console.WriteLine("Shipment added successfully.");
            else
                Console.WriteLine("Delivery Center is full.");
        }


        Console.WriteLine("\n--- All Shipments ---");

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("\nShipment " + (i + 1));
            center[i].PrintShipment();
        }


        string searchCode =
            ReadRequiredText("\nEnter a tracking code to search: ");

        Shipment found = center[searchCode];

        if (!string.IsNullOrWhiteSpace(found.TrackingCode))
        {
            Console.WriteLine("\nShipment found:");
            found.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

       
        Console.WriteLine("\n--- Struct Copy Test ---");

        DeliveryAddress originalAddress = center[0].Destination;
        DeliveryAddress copiedAddress = originalAddress;

        copiedAddress.City = "Cairo";
        copiedAddress.Street = "Makram Ebeid Street";
        copiedAddress.BuildingNumber = 20;

        Console.WriteLine(
            "Original Address: " + originalAddress.GetFullAddress());

        Console.WriteLine(
            "Copied Address: " + copiedAddress.GetFullAddress());
    }
}
