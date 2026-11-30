#  Smart Delivery Management System


—

##  Features

- Read the data of 3 shipments from the user with input validation
- Store shipments in a DeliveryCenter (up to **10 shipments**)
- Print all shipments using an integer indexer
- Search for a shipment by tracking code using a string indexer
- Calculate the estimated cost automatically: DeliveryFee + (Weight × 5)
- Demonstrate that structs are copied by value



## Project Structure

| Type | Kind | Purpose |
|——|——|———|
| DeliveryAddress | struct | Stores City, Street, and BuildingNumber |
| Shipment | struct | Shipment data with validation and calculated cost |
| DeliveryCenter | struct | Stores shipments and provides indexers |
| Program | class | Console input/output and the Main method |

—


### Question 1

a) What happens when a `DeliveryAddress` variable is copied into another variable and the copy is modified?

DeliveryAddress is a struct, which is a value type. Copying it creates an independent copy of the data. Modifying the copy does not affect the original.

b) What happens when a `Customer` variable is copied into another variable and one variable modifies the object?

Customer is a class, which is a reference type. Copying the variable copies the reference, not the object. Both variables point to the same object, so a change made through one variable is visible through the other.

### Question 2

a) Encapsulation problems in the public-field `Shipment` design

1. No validation: Weight and DeliveryFee can be set to negative values, and Description can be null or empty.
2. No access control: any outside code can change any field, even the tracking code, which should not change.
3. Exposed internals: if a field’s type or logic changes later, all code that uses it will break.
4. No calculated values: a value like the estimated cost, if stored, can become inconsistent with the other data.

b) How private fields and public properties improve the design

- Validation can be added inside the set accessor.
- Properties can be read-only or have a private setter.
- Values like EstimatedCost can be calculated on demand instead of being stored.
- The internal implementation can change without breaking the code that uses the struct.

—

##  Part 2: Code Explanation

### 1. DeliveryAddress (struct)

- Fields: City, Street, and BuildingNumber.
- The constructor initializes all fields.
- GetFullAddress() returns the complete address as one string, for example 12 Haram Street, Giza.

### 2. Shipment (struct)

All fields are private (`trackingCode`, description, weight, `deliveryFee`) and are accessed through public properties:

| Property | Behavior |
|-———|-———|
| TrackingCode | Public getter and private set (read-only from outside) |
| Description | Accepts a value only if it is not null, empty, or whitespace |
| Weight | Accepts a value only if it is greater than 0 |
| DeliveryFee | Public getter and private setter, with validation (greater than 0) |
| Destination | Public read/write auto-property |
| EstimatedCost | Calculated property returning DeliveryFee + (Weight × 5), not stored in a field |

If an invalid value is assigned, the previous valid value is kept.

### 3. Constructor Overloading

- `Shipment(string trackingCode)` calls the full constructor using : this(...) with default values: Description = “Unknown”, Weight = 1, DeliveryFee = 50, and a default address.
- `Shipment(trackingCode, description, weight, deliveryFee, destination)` validates all inputs and throws an ArgumentException if any value is invalid, so every object is created with valid data. It also uses this = default; to fully initialize the struct before the properties are used.

### 4. Methods in Shipment

- UpdateDeliveryFee(decimal newFee) updates the fee only when newFee > 0.
- PrintShipment() prints all shipment information, including the estimated cost.

### 5. DeliveryCenter (struct)

- Stores up to 10 shipments in a private Shipment[] array, with a private count that tracks how many shipments were added.
- Integer indexer:
  - get returns the shipment at the given position, or default if the index is invalid.
  - set replaces the shipment at the given position, and does nothing if the index is invalid.
- String indexer: returns the first shipment with a matching tracking code, or default if none is found.
- `AddShipment(Shipment)` adds the shipment to the first available position and returns true. It returns false if the delivery center is full.

### 6. Program and Main

- Input helpers: ReadRequiredText, ReadPositiveDouble, ReadPositiveDecimal, and ReadBuildingNumber keep asking until the user enters valid input.
- `ReadShipment(int number)` reads one shipment’s data and returns a Shipment.
- `Main` flow:
  1. Create a DeliveryCenter.
  2. Read 3 shipments and add them using AddShipment.
  3. Print the shipments using the integer indexer.
  4. Ask the user for a tracking code and search using the string indexer.
  5. Print the shipment if found, otherwise print Shipment not found.
  6. Run the struct copy test.

—

##  Struct Copy Test

The address of the first shipment is copied into a second variable, and only the copy is modified. Printing both addresses shows that the original address did not change, which proves that structs are copied by value.








