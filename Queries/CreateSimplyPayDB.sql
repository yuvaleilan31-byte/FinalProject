CREATE TABLE "Discount" (
	"Id"	INTEGER NOT NULL,
	"StoreName"	TEXT NOT NULL,
	"AdditionalDetails"	TEXT,
	"IsPrecent"	INTEGER NOT NULL,
	"Number"	INTEGER NOT NULL,
	PRIMARY KEY("Id")
)


CREATE TABLE "GiftCard" (
	"Id"	INTEGER NOT NULL,
	"Name"	TEXT NOT NULL,
	"ExpirationDate"	TEXT NOT NULL,
	PRIMARY KEY("Id")
)


CREATE TABLE "GiftCardDiscount" (
	"IdGiftCard"	INTEGER NOT NULL,
	"IdDiscount"	INTEGER NOT NULL,
	UNIQUE("IdGiftCard","IdDiscount"),
	FOREIGN KEY("IdDiscount") REFERENCES "Discount"("Id"),
	FOREIGN KEY("IdGiftCard") REFERENCES "GiftCard"("Id")
)


CREATE TABLE "User" (
	"Id"	INTEGER NOT NULL,
	"UserName"	TEXT NOT NULL UNIQUE,
	"Password"	TEXT NOT NULL,
	"UserDetailsId"	INTEGER NOT NULL,
	"Role"	TEXT NOT NULL,
	PRIMARY KEY("Id"),
	FOREIGN KEY("UserDetailsId") REFERENCES "UserDetails"("Id")
)

CREATE TABLE "UserDetails" (
	"Id"	INTEGER NOT NULL,
	"FirstName"	TEXT NOT NULL,
	"LastName"	TEXT NOT NULL,
	"Mail"	TEXT NOT NULL,
	"PhoneNumber"	TEXT NOT NULL,
	PRIMARY KEY("Id")
)