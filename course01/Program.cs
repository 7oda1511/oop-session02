//oop ass2 solution
using System;

namespace SmartDeliveryManagementSystem
{
    #region Part 01 - Theoretical Questions
    /*
    ===========================================================================
    Question 1:
    ===========================================================================
    a) What is the difference between a class and a struct?

       1. Type & Memory Allocation:
          - Class is a Reference Type that acts as a blueprint for creating objects.
            The reference (4 or 8 bytes depending on OS) is stored on the Stack,
            while the actual object is allocated on the Heap.
          - Struct is a Value Type. Its data is stored directly on the Stack
            (or inline within its containing type).

       2. Reference Behavior vs. Value Behavior (Assignment):
          - Class: Assigning one reference variable to another copies the memory
            address (reference), so both variables point to the same object on the Heap.
          - Struct: Assigning one struct variable to another copies the entire
            value, creating two independent copies.

       3. Inheritance:
          - Class supports inheritance (a class can inherit properties and
            behaviors from another class and implement interfaces).
          - Struct does NOT support inheritance from other structs or classes
            (it can only implement interfaces).

       4. Nullability:
          - A class reference can refer to null by default.
          - A struct cannot be null unless explicitly declared as Nullable (T?).

       5. Constructors:
          - Class: Provides a default parameterless constructor only if no
            user-defined constructor exists. Supports finalizers (destructors).
          - Struct: Always has an implicit parameterless constructor that
            initializes fields to their default values. Does not support finalizers.

    ---------------------------------------------------------------------------
    b) Why are classes more suitable than structs for large applications?

       1. Memory & Performance Efficiency:
          - Large objects have many fields; passing them as structs copies all
            data by value every time, causing high memory and CPU overhead.
            Classes pass only a small reference (4 or 8 bytes).

       2. Support for Inheritance & Polymorphism:
          - Large applications need inheritance, method overriding, and
            polymorphism to model complex domain hierarchies cleanly and
            extensibly—features that structs do not support.

       3. Shared State & Reference Semantics:
          - Business entities (like Shipment or DeliveryCenter) often need to
            be shared and modified across different parts of the system, which
            reference types handle naturally.

    ===========================================================================
    Question 2:
    ===========================================================================
    a) Which class is the parent class?
       - Shipment (Base Class / Parent Class)

    b) Which class is the child class?
       - ExpressShipment (Derived Class / Child Class)

    c) What members are inherited by ExpressShipment?
       - The public property `TrackingCode` from `Shipment` (as well as the
         inherited members from `System.Object`, such as ToString(), Equals(),
         GetHashCode(), and GetType()).

    d) Why is inheritance better than duplicating the same code in multiple classes?
       - Code Reusability: Common fields, properties, and methods are written
         once in the parent class instead of repeating them in every child class.
       - Easier Maintenance: Any bug fix or update to shared logic is done in
         one place (the parent class) and automatically applies to all child classes.
       - Polymorphism & Extensibility: A parent class reference (e.g., Shipment)
         can refer to an instance of Shipment or any type that inherits from it
         (StandardShipment, ExpressShipment, InternationalShipment), making it
         easy to store and process all shipment types uniformly in one array.
    */
    #endregion

    #region Part 02 - DeliveryAddress Struct (Value Object)
    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public string BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, string buildingNumber)
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("City cannot be null, empty, or whitespace.");
            if (string.IsNullOrWhiteSpace(street))
                throw new ArgumentException("Street cannot be null, empty, or whitespace.");
            if (string.IsNullOrWhiteSpace(buildingNumber))
                throw new ArgumentException("Building number cannot be null, empty, or whitespace.");

            City = city.Trim();
            Street = street.Trim();
            BuildingNumber = buildingNumber.Trim();
        }

        public override string ToString()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }
    #endregion

    #region Part 02 - Shipment Base Class
    public class Shipment
    {
        private string _trackingCode = string.Empty;
        private string _description = string.Empty;
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get => _trackingCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be null, empty, or whitespace.");
                _trackingCode = value.Trim();
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be null, empty, or whitespace.");
                _description = value.Trim();
            }
        }

        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Weight), "Weight must be greater than 0.");
                _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(DeliveryFee), "Delivery fee must be greater than or equal to 0.");
                _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);

        // Constructor Overloading & Chaining
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee)
            : this(trackingCode, description, weight, deliveryFee, new DeliveryAddress("Cairo", "Main Street", "1"))
        {
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight} KG");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
            Console.WriteLine($"Destination    : {Destination}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }
    }
    #endregion

    #region Part 02 - Derived Shipment Classes (Inheritance)
    public class StandardShipment : Shipment
    {
        // Constructor chaining using base(...)
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee)
            : base(trackingCode, description, weight, deliveryFee)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            base.PrintShipment();
        }
    }

    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(ExtraFee), "Extra fee must be greater than or equal to 0.");
                _extraFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee)
        {
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight} KG");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
            Console.WriteLine($"Destination    : {Destination}");
            Console.WriteLine($"Extra Fee      : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        private string _destinationCountry = string.Empty;
        private decimal _customsFee;

        public string DestinationCountry
        {
            get => _destinationCountry;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Destination country cannot be null, empty, or whitespace.");
                _destinationCountry = value.Trim();
            }
        }

        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(CustomsFee), "Customs fee must be greater than or equal to 0.");
                _customsFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Description         : {Description}");
            Console.WriteLine($"Weight              : {Weight} KG");
            Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
            Console.WriteLine($"Destination         : {Destination}");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }
    }
    #endregion

    #region Part 02 - DeliveryCenter Class
    public class DeliveryCenter
    {
        private const int MaxCapacity = 20;
        private string _centerName = string.Empty;
        private readonly Shipment?[] _shipments = new Shipment?[MaxCapacity];
        private int _count = 0;

        public string CenterName
        {
            get => _centerName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Center name cannot be null, empty, or whitespace.");
                _centerName = value.Trim();
            }
        }

        public int Count => _count;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        // Indexer by integer position
        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    return null;
                return _shipments[index];
            }
            set
            {
                if (index >= 0 && index < _count && value != null)
                    _shipments[index] = value;
            }
        }

        // Indexer by TrackingCode
        public Shipment? this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i] != null &&
                        _shipments[i]!.TrackingCode.Equals(trackingCode.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        return _shipments[i];
                    }
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            if (_count >= MaxCapacity)
            {
                Console.WriteLine("Delivery center is full (max 20 shipments).");
                return false;
            }

            if (this[shipment.TrackingCode] != null)
            {
                Console.WriteLine($"A shipment with tracking code '{shipment.TrackingCode}' already exists.");
                return false;
            }

            _shipments[_count++] = shipment;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i] != null &&
                    _shipments[i]!.TrackingCode.Equals(trackingCode.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < _count - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }
                    _shipments[_count - 1] = null;
                    _count--;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine($"Delivery Center: {CenterName}");
            Console.WriteLine("==========================================");

            if (_count == 0)
            {
                Console.WriteLine("No shipments stored.");
                return;
            }

            for (int i = 0; i < _count; i++)
            {
                _shipments[i]?.PrintShipment();
                Console.WriteLine("==========================================");
            }
        }
    }
    #endregion

    #region Part 02 - Main Program
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1 & 2. Create DeliveryCenter and read center name from user
            string centerName = ReadNonEmptyString("Enter Delivery Center Name: ");
            DeliveryCenter center = new DeliveryCenter(centerName);

            // 3 & 6. Create StandardShipment and read its data
            Console.WriteLine("\n--- Enter Standard Shipment Data ---");
            StandardShipment standardShipment = CreateStandardShipment();

            // 4 & 6. Create ExpressShipment and read its data
            Console.WriteLine("\n--- Enter Express Shipment Data ---");
            ExpressShipment expressShipment = CreateExpressShipment();

            // 5 & 6. Create InternationalShipment and read its data
            Console.WriteLine("\n--- Enter International Shipment Data ---");
            InternationalShipment internationalShipment = CreateInternationalShipment();

            // 7. Add the shipments to the delivery center
            Console.WriteLine();
            if (center.AddShipment(standardShipment))
                Console.WriteLine("Shipment Added Successfully.");
            if (center.AddShipment(expressShipment))
                Console.WriteLine("Shipment Added Successfully.");
            if (center.AddShipment(internationalShipment))
                Console.WriteLine("Shipment Added Successfully.");

            // 8. Print all shipments
            Console.WriteLine();
            center.PrintAllShipments();

            // 9. Search for a shipment using the tracking code indexer
            string searchCode = ReadNonEmptyString("\nEnter Tracking Code to Search: ");
            Shipment? foundShipment = center[searchCode];
            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine($"Shipment with Tracking Code '{searchCode}' not found.");
            }

            // 10. Remove one shipment using its tracking code
            string removeCode = ReadNonEmptyString("\nEnter Tracking Code to Remove: ");
            if (center.RemoveShipment(removeCode))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine($"Shipment with Tracking Code '{removeCode}' not found.");

            // 11. Print the remaining shipments
            Console.WriteLine("\n==========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("==========================================");
            for (int i = 0; i < center.Count; i++)
            {
                Console.WriteLine($"Tracking Code: {center[i]?.TrackingCode}");
            }
        }

        #region Input Helper Methods
        private static StandardShipment CreateStandardShipment()
        {
            string trackingCode = ReadNonEmptyString("Tracking Code: ");
            string description = ReadNonEmptyString("Description: ");
            decimal weight = ReadDecimal("Weight (KG): ", minExclusive: 0);
            decimal deliveryFee = ReadDecimal("Delivery Fee (EGP): ", minInclusive: 0);
            DeliveryAddress address = ReadAddress();

            return new StandardShipment(trackingCode, description, weight, deliveryFee, address);
        }

        private static ExpressShipment CreateExpressShipment()
        {
            string trackingCode = ReadNonEmptyString("Tracking Code: ");
            string description = ReadNonEmptyString("Description: ");
            decimal weight = ReadDecimal("Weight (KG): ", minExclusive: 0);
            decimal deliveryFee = ReadDecimal("Delivery Fee (EGP): ", minInclusive: 0);
            decimal extraFee = ReadDecimal("Extra Fee (EGP): ", minInclusive: 0);
            DeliveryAddress address = ReadAddress();

            return new ExpressShipment(trackingCode, description, weight, deliveryFee, address, extraFee);
        }

        private static InternationalShipment CreateInternationalShipment()
        {
            string trackingCode = ReadNonEmptyString("Tracking Code: ");
            string description = ReadNonEmptyString("Description: ");
            decimal weight = ReadDecimal("Weight (KG): ", minExclusive: 0);
            decimal deliveryFee = ReadDecimal("Delivery Fee (EGP): ", minInclusive: 0);
            string destinationCountry = ReadNonEmptyString("Destination Country: ");
            decimal customsFee = ReadDecimal("Customs Fee (EGP): ", minInclusive: 0);
            DeliveryAddress address = ReadAddress();

            return new InternationalShipment(trackingCode, description, weight, deliveryFee, address, destinationCountry, customsFee);
        }

        private static DeliveryAddress ReadAddress()
        {
            string city = ReadNonEmptyString("City: ");
            string street = ReadNonEmptyString("Street: ");
            string building = ReadNonEmptyString("Building Number: ");
            return new DeliveryAddress(city, street, building);
        }

        private static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();
                Console.WriteLine("Invalid input. Value cannot be empty.");
            }
        }

        private static decimal ReadDecimal(string prompt, decimal? minInclusive = null, decimal? minExclusive = null)
        {
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out decimal value))
                {
                    if (minExclusive.HasValue && value <= minExclusive.Value)
                    {
                        Console.WriteLine($"Invalid input. Value must be greater than {minExclusive.Value}.");
                        continue;
                    }
                    if (minInclusive.HasValue && value < minInclusive.Value)
                    {
                        Console.WriteLine($"Invalid input. Value must be greater than or equal to {minInclusive.Value}.");
                        continue;
                    }
                    return value;
                }
                Console.WriteLine("Invalid number. Please enter a valid numeric value.");
            }
        }
        #endregion
    }
    #endregion
}