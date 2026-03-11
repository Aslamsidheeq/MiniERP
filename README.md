**Mini-ERP**



As there was a system configuration issue for SQL Server in the local system,

Did the project with MySQL with permission.



SQL Script to create database, tables and stored procedure attached.

Initial seed data for admin user also included in that file.



**Modules:**
*Authentication*

*Customers*

*Products
Stock
Sales*

*Insights*





* Change connection strings.

* Since the launch browser feature is enabled in launchSettings.json, running the project will automatically open the browser.
* Navigate to the /swagger endpoint from the routed browser path to view the list of available API endpoints.



* On register endpoint - user registration
* Copy the bearer token returned in the response.
* Input the bearer token just as it is in the authorize section value to move further to access protected endpoints.
* Delete operations are restricted to admin user only.



Architecture:

Clean architecture + MediatR + CQRS + EFCore

