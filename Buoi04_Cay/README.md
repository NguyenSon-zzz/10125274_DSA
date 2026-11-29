# 10125274_DSA
Nguyễn Ngọc Sơn_10125274_124251

## Bài đã làm

| Bài | Nội dung |
|-----|----------|
| 1 | Đếm số nút trên cây nhị phân |
| 2 | Tính tổng giá trị các nút trên cây nhị phân |
| 3 | Hiển thị giá trị các nút trên cây nhị phân |
| 4 | Hiển thị giá trị các nút có giá trị chẵn trên cây nhị phân |
| 5 | Đếm số nút có giá trị chẵn trên cây nhị phân |
| 6 | Đếm số con của một nút trên cây nhị phân |
| 7 | Hiển thị giá trị các nút trên cây con trái của cây nhị phân |
| 8 | Duyệt cây nhị phân theo các thứ tự NLR, LNR, LRN |

## Lệnh chạy

```bash
dotnet run 1
dotnet run 2
dotnet run 3
dotnet run 4
dotnet run 5
dotnet run 6
dotnet run 7
dotnet run 8
```

Có thể dùng `bai1` đến `bai8` thay cho `1` đến `8`. Nếu không truyền tham số, chương trình sẽ đọc tên bài từ bàn phím.

## Kết quả chạy
### Bài 1

```
Nhap so nut: 5
Nut thu 1: 4
Nut thu 2: 2
Nut thu 3: 6
Nut thu 4: 1
Nut thu 5: 3
Cay (NLR): 4 2 1 3 6
So nut: 5
```

### Bài 2

```
Nhap so nut: 5
Nut thu 1: 4
Nut thu 2: 2
Nut thu 3: 6
Nut thu 4: 1
Nut thu 5: 3
Cay (NLR): 4 2 1 3 6
Tong cac nut: 16
```

### Bài 3

```
Nhap so nut: 5
Nut thu 1: 4
Nut thu 2: 2
Nut thu 3: 6
Nut thu 4: 1
Nut thu 5: 3
Cac nut: 4 2 1 3 6
```

### Bài 4

```
Nhap so nut: 5
Nut thu 1: 4
Nut thu 2: 2
Nut thu 3: 6
Nut thu 4: 1
Nut thu 5: 3
Cay (NLR): 4 2 1 3 6
Cac nut chan: 4 2 6
```

### Bài 5

```
Nhap so nut: 5
Nut thu 1: 4
Nut thu 2: 2
Nut thu 3: 6
Nut thu 4: 1
Nut thu 5: 3
Cay (NLR): 4 2 1 3 6
So nut chan: 3
```

### Bài 6

```
Nhap so nut: 5
Nut thu 1: 4
Nut thu 2: 2
Nut thu 3: 6
Nut thu 4: 1
Nut thu 5: 3
Cay (NLR): 4 2 1 3 6
Nhap nut can dem con: 4
Nut 4 co 2 con
Tong so con chau: 4
```

```
Nhap so nut: 5
Nut thu 1: 4
Nut thu 2: 2
Nut thu 3: 6
Nut thu 4: 1
Nut thu 5: 3
Cay (NLR): 4 2 1 3 6
Nhap nut can dem con: 9
Khong co nut 9
```

Ngoài số con trực tiếp, chương trình còn in tổng số con cháu của nút đó. Nếu giá trị nhập không có trên cây thì in `Khong co nut`.

### Bài 7

```
Nhap so nut: 5
Nut thu 1: 4
Nut thu 2: 2
Nut thu 3: 6
Nut thu 4: 1
Nut thu 5: 3
Cay (NLR): 4 2 1 3 6
Cay con trai: 2 1 3
```

### Bài 8

```
Nhap so nut: 5
Nut thu 1: 4
Nut thu 2: 2
Nut thu 3: 6
Nut thu 4: 1
Nut thu 5: 3
NLR: 4 2 1 3 6
LNR: 1 2 3 4 6
LRN: 1 3 2 6 4
```