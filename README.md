# roy o roggers mack

# Skolproject i programering C#

PLanen är att laga ett program för ett kassasystem i en bensinmack finns 3 olika bränsle E95 E98 och Disel butiken har även lite annat gott o
blandat som man kan lägga till, ta bort eller editera. Man ska kunna välja o lägga till saker på köplistan och en få ett kvitto med total summan

Databas jag funderar på ser ut typ

# Fuel
* Id Primekey
* Name string
* Price Float

För att hålla koll på bränsle och dess typer

# Products
* Id Primekey
* Name String
* Price Float

# Sales
* Id Primekey
* Date Datetime
* Total

# SalesItems
* Id Primekey
* Saleid ForeignKey
* FuelId ForeignKey
* ProductId ForeignKey
* Qty Float
* UnityPrice Float

![WireFrame plan](images/plan.png)