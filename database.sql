-- Proqram bunları özü yaradır (db.createdatabase). Bu fayl yalnız izah üçündür.
create database rentcardb;
go
use rentcardb;
go

create table cars (
    id int identity primary key,
    brand nvarchar(50) not null,
    model nvarchar(50) not null,
    caryear int not null,
    plate nvarchar(20) not null unique,
    dailyprice decimal(10,2) not null,
    isavailable bit not null default 1
);

create table customers (
    id int identity primary key,
    fullname nvarchar(100) not null,
    phone nvarchar(20),
    licenseno nvarchar(30) not null
);

create table rentals (
    id int identity primary key,
    carid int not null references cars(id),
    customerid int not null references customers(id),
    startdate date not null,
    enddate date not null,
    totalprice decimal(10,2) not null,
    isreturned bit not null default 0
);

-- nümunə join sorğusu
select r.id, c.brand, c.model, cu.fullname, r.startdate, r.enddate, r.totalprice
from rentals r
join cars c on c.id = r.carid
join customers cu on cu.id = r.customerid;
