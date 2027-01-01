Rock-Paper-Scissors CRC dizaynımı qiymətləndir:

CRC Card 1
Class: Player
Responsibilities:
Oyunçunun adı
cari seçimi
qelebe sayı
Collaborators:
Choice enum

CRC Card 2
Class: Round
Responsibilities:
Qalibi müəyyənləşdirir
raundun nəticəsini saxayırvə qaytarır

Collaborators:
Player
Choice

CRC Card 3
Class: Game
Responsibilities:
İki oyuçunun ve oyunun dovrünü idarə edir
umumi heç-heşı sayını izləyir
raund nəticəsini və ümumihesabı göstərir

Collaborators:
Player
Round

Enumerations:
Choice: Rock, Paper, Scissors
RoundResult: Player1Win, Player2Win, Draw
