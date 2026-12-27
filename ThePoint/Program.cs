using ThePoint;

Point origin = new Point();
Point firstPoint = new Point(2, 3);
Point secondPoint = new Point(-4, 0);

Console.WriteLine($"The origin point: ({origin.X}, {origin.Y}), \nfirst point : ({firstPoint.X}, {firstPoint.Y}), \nsecond point: ({secondPoint.X}, {secondPoint.Y})");

/*
 * X və Y properties niyə immutable deyil?
 * Deyil çünki public int X { get; set; } kimi təyin olunublarşPoint obyekti yaradilandan sonra onlari kənardan dəyişmək mümkündür.
 * 
 * Niyə onları mutable yaratmağa qərar verdin?
 * 
 * çünki koordinatlarin sonradan dəyişdirilə bilmə ehtimalı olduğu üçün daha dinamik bir struktur saxlamaq istədim 
 * 
 * 
 * */