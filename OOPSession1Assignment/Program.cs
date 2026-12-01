
namespace OOPSession1Assignment
{
    //public struct DeliveryAddress
    //{
    //    public string City;
    //    public string Street;

    //}

    class Customer
    {
        public string Name;

    }

    //public struct Shipment
    //{
    //    public string description;
    //    public double Weight;
    //    public decimal DeliveryFee;
    //}

    #region Part 2 : practical

    // 1-

    struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }
        public DeliveryAddress(string city="not assigned",string street = "not assigned", int buildingNumber = 0)

        {
            this.City = city;
            this.Street = street;
            this.BuildingNumber = buildingNumber;

        }
        public void GetFullAddress()
        {
            Console.WriteLine($"{City} {Street} {BuildingNumber}");
        }
    }


    #endregion

    #region 2-

    struct Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private string destination;

        public string DeliveryAddress { get { return trackingCode; }
            set {
            if(!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
                    
            }
        }

        public string Descritpion {
            get { return description; }
            set
            {
            if (!string.IsNullOrWhiteSpace(value))
                  description = value;
            }
        
        }
        public decimal Weight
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
        public string Destination
        {
            get { return destination; }
            set { destination = value; }
        }
        public decimal EstimatedCost
        {
            get { return deliveryFee + (weight * 5); }
        }
        

        //constructor overloading
        //1-
        public Shipment(string trackingCode)
        {
            this.trackingCode = "";
            this.description = "unknown";
            this.weight = 1;
            this.deliveryFee = 50;
            this.destination = "unknown";

            this.trackingCode = trackingCode;
        }
        //2-
        public Shipment(string trackingCode, string description,
                decimal weight, decimal deliveryFee, string destination)
        {
            this.trackingCode = "";
            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;
            this.destination = "Unknown";

            this.trackingCode = trackingCode;
            this.description= description;
            this.weight= weight;
            this.deliveryFee = deliveryFee;
            this.destination= destination;
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }
        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {trackingCode}");
            Console.WriteLine($"Description: {description}");
            Console.WriteLine($"Weight: {weight}");
            Console.WriteLine($"Delivery Fee: {deliveryFee}");
            Console.WriteLine($"Destination: {destination}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
    }

    #endregion

    #region 5-

    // indexers


    #endregion

   

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1

            DeliveryAddress address = new DeliveryAddress();
            address.City = "random city";
            address.Street = "random street";

            DeliveryAddress address2 = address;
            address2.City = "a different random city";
            Console.WriteLine(address.City);

            //when the copy is modified the original value doesn't change


            Customer customer1 = new Customer();
            customer1.Name = "random name";
            Customer customer2 = new Customer();
            customer2 = customer1;
            customer2.Name = "a different random name";
            Console.WriteLine(customer1.Name);

            // in the class when the copied variable is modified the original value changes as well


            #endregion

            #region Question 2
            //1- the description field is public which means it can be changed from anywhere within the project
            //2- other classes can change the data with nothing stopping that change
            //3- no validation on assigning the values

            // we can use properties with getters and setters which protects the data
            #endregion

            #region Part 2 : practical 

            //a delivery address struct
            DeliveryAddress address1 = new DeliveryAddress();
            address1.City = "cairo";
            address1.Street = "ramees";
            address1.BuildingNumber = 10;

            DeliveryAddress address3 = address1;
            address3.City = "alexandria";
            address1.GetFullAddress();
            address3.GetFullAddress();

            // the original street is still cairo
            #endregion

         

        }
    }
}
