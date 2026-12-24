STAYBNB - ACADEMIC PROJECT


Staybnb is a web-based accommodation booking system developed using ASP.NET Core MVC. The platform allows:
	-> Guest users to browse available accommodation properties, view property details, check availability and submit booking requests.
	-> Guests can register as hosts, apply to become hosts, create and manage property listings, respond to booking requests and manage their guests.
	-> The system also includes an administrator role responsible for managing users, reviewing host applications and monitoring platform activities.
The project demonstrates the use of web development technologies, database management, authentication, authorisation and CRUD (Create, Read, Update and Delete) operations.



TECHNOLOGIES USED IN THIS PROJECT:
	Backend development:
		* C#						(Programming language used for application logic)
		* ASP.NET Core MVC			(Web development framework)
		* Entity Framework Core		(Object-relational mapper to communicate and interact with the database)
		* ASP.NET Core Identity		(Used for registrations, login, authentication, password management and role-based authorisation)

	Frontend development:
		* HTML5						(Structure and layout)
		* CSS3						(Style the user interface)
		* JavaScript				(Interactive functionality of different application features)
		* Razor Views				(Generate dynamic web pages by combining HTML with C# code)


DEVELOPMENT TOOLS:
	-> Microsoft Visual Studio 2022
	-> Git and GitHub


DATABASE DESCRIPTION:
	StayBnb uses Microsoft SQL Server LocalDB as its database management system.
	-> Database name: staybnbDb
	The database connection is configured in the appsettings.json file using:
		"ConnectionStrings": {
			"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=staybnbDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
		}

DATABASE ENTITIES: 
	ApplicationUsers	-> Stores user account information, including names, email addresses and account details.
	HostProperties		-> Stores accommodation property information, including descriptions, prices, addresses and availability settings.
	Bookings			-> Stores guest booking requests, dates, number of travellers, pricing and booking statuses.
	PropertyImages		-> Stores property image references.
	Amenities			-> Stores amenities associated with accommodation properties.
	PropertyAmenities	-> Connects properties to their selected amenities.
	HostApplications	-> Stores applications submitted by users who want to become hosts.
	Notifications		-> Stores notifications sent to guests, hosts and administrators.
	Messages			-> Stores conversations and messages exchanged between users.
	Reviews				-> Stores guest reviews and property ratings.
	WishlistItems		-> Stores properties saved by guests.
	GuestDocuments		-> Stores guest document references associated with bookings.
	Payments			-> Stores payment records and their statuses.
	ActivityLogs		-> Records important actions performed within the application.


USER ROLES:
	
	GUEST
		-> Register and log in.
		-> Browse available accommodation.
		-> View property details, images and amenities.
		-> Check property availability.
		-> Select check-in and check-out dates.
		-> View estimated booking prices.
		-> Submit booking requests.
		-> View and manage their bookings.
		-> Request booking cancellations.
		-> Upload guest document links.
		-> Send and receive messages.
		-> Submit property reviews.
		-> Manage their profiles.
	HOST
		-> Create and manage multiple property listings.
		-> Upload property images.
		-> Add property amenities.
		-> Set accommodation prices and additional fees.
		-> Specify check-in instructions.
		-> View booking requests.
		-> Approve or reject booking requests.
		-> Respond to cancellation requests.
		-> Communicate with guests.
		-> View and download booking invoices.
		-> Manage their profiles and notifications.
	SUPER ADMIN/ADMIN 
		-> Access the administration dashboard.
		-> Manage user accounts.
		-> Review and approve or reject host applications.
		-> Promote users to the Host role.
		-> Monitor application activity through activity logs.
		-> Manage platform users and administrative operations.

=====================================================================================================================
HOW TO RUN THE PROJECT
=====================================================================================================================
Before running the project, make sure the following software is installed:
	1. Microsoft Visual Studio 2022.
	2. A compatible .NET SDK matching the project's target framework.
	3. ASP.NET and web development workload in Visual Studio.
	4. SQL Server Express LocalDB.
	5. Entity Framework Core tools.

	STEP 1: DOWNLOAD THE PROJECT
		
		Download or clone the StayBnb project repository from GitHub.
		If using Git, run: git clone [GitHub Respository URL]
		
		-- ALTERNATIVELY, download the project as a ZIP file and extract it to your computer.


	STEP 2: OPEN THE PROJECT
		
		1. Open Microsoft Visual Studio 2022.
		2. Select Open a project or solution.
		3. Locate the extracted Staybnb project folder.
		4. Open the staybnb.sln solution file, if available.
		5. Allow Visual Studio to restore the required NuGet packages.


	STEP 3: CONFIGURE THE DATABASE

		Open the appsettings.json file.
		Check that the database connection string points to SQL Server LocalDB:
			"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=staybnbDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
		Make sure SQL Server LocalDB is installed and running.


	STEP 4: CREATE OR UPDATE THE DATABASE

		In Visual Studio:
			1. Open Tools.
			2. Select NuGet Package Manager.
			3. Open Package Manager Console.
			4. Set the Default Project to staybnb.
			5. Execute:
					Update-Database
			
			Entity Framework Core will apply the existing migrations and create or update the staybnbDb database.


	STEP 5: BUILD THE PROJECT
		
		In Visual Studio, select:			Build → Build Solution
		Alternatively, use:					dotnet build
		
		Ensure that the project builds successfully before running it.

	
	STEP 6: RUN THE APPLICATION

		Press F5 or click the green Start button in Visual Studio.
		The application will start using the configured development launch profile and open in your default browser.
		You can now register a new account or log in to explore the system.

=========================================================================================================================================
DEFAULT LOGIN DETAILS FOR THE SUPER ADMIN / ADMIN USER ACCOUNT:
=========================================================================================================================================
		EMAIL		: admin@staybnb.local 
		PASSWORD	: 	StaybnbAdmin12345
