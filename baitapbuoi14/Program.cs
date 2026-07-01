// See https://aka.ms/new-console-template for more information

//Bai 1: Animal

using baitapbuoi14;
using baitapbuoi14.bai_2;
using baitapbuoi14.bai_3;

Dog d1 = new Dog("Dog");
Cat c1 = new Cat("Cat");
Duck d2 = new Duck("Duck");

d1.Eat();
d1.Sound();

d2.Eat();
d2.Sound();

c1.Eat();
c1.Sound();

//Bai 2: Vehicle

Car car = new Car("Car", 100);
Boat boat = new Boat("Boat", 50);
Bike bike = new Bike("Bike", 25);

car.Start();
car.Move();
car.Stop();

boat.Start();
boat.Move();
boat.Stop();

bike.Start();
bike.Move();
bike.Stop();

//Bai 3: IFly
Superman spm = new Superman();
Bird bird = new Bird();
Airplane airplane = new Airplane(1000);

spm.Fly();
bird.Fly();
airplane.Fly();

//Bai 4: Nhiều Interface

