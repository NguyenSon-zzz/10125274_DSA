# 10125274_DSA
Nguyễn Ngọc Sơn_10125274_124251

## Bài đã làm

| Bài | Nội dung |
|-----|----------|
| 1 | Nhập danh sách sinh viên (mã, họ tên, 3 điểm), tính điểm trung bình và sắp xếp giảm dần theo điểm TB (Selection Sort) |
| 2 | Nhập danh sách sinh viên và sắp xếp tăng dần theo họ tên (Selection Sort) |
| TH3 | Nhập mảng số nguyên, sắp xếp bằng Bubble Sort, Insertion Sort hoặc Selection Sort tùy chọn |
| TH4 | Quản lý danh sách sinh viên bằng menu: nhập, hiển thị, sắp xếp theo Tên, MaSV, DiemTB (Bubble Sort) |
| TH5 | Tìm kiếm giá trị X trong mảng bằng Linear Search và Binary Search |
| TH6 | Quản lý sinh viên và xây dựng cây nhị phân tìm kiếm (BST) theo MaSV: tìm kiếm, duyệt LNR, lọc sinh viên DiemTB > 7 |
| TK1 | Quản lý danh bạ: tìm tuần tự theo SĐT/tên, sắp xếp theo tên, tìm nhị phân theo tên, thêm và xóa người dùng |
| TK2 | Cây BST sinh viên (MaSV, Ten, DiemTB): thêm, tìm, xóa, duyệt LNR, kiểm tra tính chất BST |

## Lệnh chạy

```bash
dotnet run 1
dotnet run 2
dotnet run th3
dotnet run th4
dotnet run th5
dotnet run th6
dotnet run tk1
dotnet run tk2
```

Có thể dùng `bai1`, `bai2`, `baith3`, `baith4`, `baith5`, `baith6`, `baitk1`, `baitk2` thay cho tên ngắn. Không phân biệt chữ hoa/thường. Nếu không truyền tham số, chương trình sẽ đọc tên bài từ bàn phím. Nếu nhập tên bài không tồn tại, chương trình in `Không có bài này`.

## Kết quả chạy

### Bài 1

```
Nhap so sinh vien: 3
Sinh vien thu 1:
Ma sinh vien: SV01
Ho ten: An
Diem mon 1: 8
Diem mon 2: 7
Diem mon 3: 9
Sinh vien thu 2:
Ma sinh vien: SV02
Ho ten: Binh
Diem mon 1: 5
Diem mon 2: 6
Diem mon 3: 7
Sinh vien thu 3:
Ma sinh vien: SV03
Ho ten: Chi
Diem mon 1: 9
Diem mon 2: 9
Diem mon 3: 9
Danh sach ban dau:
Ma        Ho ten                   Mon 1   Mon 2   Mon 3   TB
SV01      An                       8       7       9       8.00
SV02      Binh                     5       6       7       6.00
SV03      Chi                      9       9       9       9.00
Danh sach theo diem trung binh tu cao xuong thap:
Ma        Ho ten                   Mon 1   Mon 2   Mon 3   TB
SV03      Chi                      9       9       9       9.00
SV01      An                       8       7       9       8.00
SV02      Binh                     5       6       7       6.00
```

### Bài 2

```
Nhap so sinh vien: 3
(nhập Binh - SV01, Chi - SV02, An - SV03 với các điểm bất kỳ)
Danh sach ban dau:
Ma        Ho ten                   Mon 1   Mon 2   Mon 3   TB
SV01      Binh                     5       6       7       6.00
SV02      Chi                      9       9       9       9.00
SV03      An                       8       7       9       8.00
Danh sach theo ho ten:
Ma        Ho ten                   Mon 1   Mon 2   Mon 3   TB
SV03      An                       8       7       9       8.00
SV01      Binh                     5       6       7       6.00
SV02      Chi                      9       9       9       9.00
```

### Bài TH3

```
Nhap so phan tu: 5
arr[0] = 5
arr[1] = 2
arr[2] = 9
arr[3] = 1
arr[4] = 7
Mang ban dau: 5 2 9 1 7
1. Bubble Sort
2. Insertion Sort
3. Selection Sort
Chon giai thuat: 2
Mang sau khi sap xep: 1 2 5 7 9
```

Nếu nhập lựa chọn khác 1, 2, 3 thì in `Lua chon khong hop le` và kết thúc.

### Bài TH4

```
1. Nhap danh sach sinh vien
2. Hien thi danh sach
3. Sap xep theo Ten (alphabet)
4. Sap xep theo MaSV (tang dan)
5. Sap xep theo DiemTB (giam dan)
0. Thoat
Chon: 1
Nhap so sinh vien: 3
Sinh vien thu 1:
Ma sinh vien: SV02
Ten: Binh
Ngay sinh: 12/05/2005
Que quan: Ha Noi
Lop: CNTT1
DiemTB: 7.5
Sinh vien thu 2:
Ma sinh vien: SV03
Ten: An
Ngay sinh: 01/09/2005
Que quan: Hai Phong
Lop: CNTT1
DiemTB: 8.2
Sinh vien thu 3:
Ma sinh vien: SV01
Ten: Chi
Ngay sinh: 20/03/2005
Que quan: Nam Dinh
Lop: CNTT2
DiemTB: 6.8
Chon: 3
MaSV      Ten                 Ngay sinh   Que quan       Lop       DiemTB
SV03      An                  01/09/2005  Hai Phong      CNTT1     8.20
SV02      Binh                12/05/2005  Ha Noi         CNTT1     7.50
SV01      Chi                 20/03/2005  Nam Dinh      CNTT2     6.80
Chon: 4
MaSV      Ten                 Ngay sinh   Que quan       Lop       DiemTB
SV01      Chi                 20/03/2005  Nam Dinh      CNTT2     6.80
SV02      Binh                12/05/2005  Ha Noi         CNTT1     7.50
SV03      An                  01/09/2005  Hai Phong      CNTT1     8.20
Chon: 5
MaSV      Ten                 Ngay sinh   Que quan       Lop       DiemTB
SV03      An                  01/09/2005  Hai Phong      CNTT1     8.20
SV02      Binh                12/05/2005  Ha Noi         CNTT1     7.50
SV01      Chi                 20/03/2005  Nam Dinh      CNTT2     6.80
Chon: 0
```

Nếu danh sách chưa có dữ liệu thì in `Danh sach rong`.

### Bài TH5

```
Nhap so phan tu: 5
arr[0] = 1
arr[1] = 3
arr[2] = 5
arr[3] = 7
arr[4] = 9
Nhap gia tri X can tim: 7
Linear Search: tim thay o vi tri 3 (tinh tu 0)
Binary Search: tim thay o vi tri 3 (tinh tu 0)
```

```
Nhap so phan tu: 5
arr[0] = 1
arr[1] = 3
arr[2] = 5
arr[3] = 7
arr[4] = 9
Nhap gia tri X can tim: 4
Linear Search: khong ton tai
Binary Search: khong ton tai
```

Binary Search chỉ cho kết quả đúng khi mảng đã được sắp xếp tăng dần.

### Bài TH6

```
1. Nhap danh sach sinh vien
2. Hien thi danh sach
3. In sinh vien co DiemTB > 7
4. Xay dung cay BST theo MaSV
5. Tim sinh vien theo MaSV trong cay
6. Duyet cay (LNR)
0. Thoat
Chon: 1
(nhập 3 sinh vien: SV02 - Binh - 7.5, SV03 - An - 8.2, SV01 - Chi - 6.8)
Chon: 3
MaSV      Ten                 Ngay sinh   Que quan       Lop       DiemTB
SV02      Binh                12/05/2005  Ha Noi         CNTT1     7.50
SV03      An                  01/09/2005  Hai Phong      CNTT1     8.20
Chon: 4
Da xay dung cay BST
Chon: 5
Nhap MaSV can tim: SV03
MaSV      Ten                 Ngay sinh   Que quan       Lop       DiemTB
SV03      An                  01/09/2005  Hai Phong      CNTT1     8.20
Chon: 5
Nhap MaSV can tim: SV09
Khong tim thay sinh vien SV09
Chon: 6
SV01      Chi                 20/03/2005  Nam Dinh      CNTT2     6.80
SV02      Binh                12/05/2005  Ha Noi         CNTT1     7.50
SV03      An                  01/09/2005  Hai Phong      CNTT1     8.20
Chon: 0
```

Nếu chưa xây dựng cây thì chức năng 5 in `Cay rong, hay xay dung cay truoc`. Nếu có MaSV trùng thì chỉ giữ nút đầu tiên khi chèn vào cây.

### Bài TK1

```
1. Nhap danh sach nguoi dung
2. Hien thi danh sach
3. Tim tuan tu theo so dien thoai
4. Tim tuan tu theo ten
5. Sap xep theo ten
6. Tim nhi phan theo ten
7. Them nguoi dung
8. Xoa nguoi dung (theo so dien thoai)
0. Thoat
Chon: 1
Nhap so nguoi dung: 3
Nguoi dung thu 1:
Ten: Minh
So dien thoai: 0901111111
Nguoi dung thu 2:
Ten: An
So dien thoai: 0902222222
Nguoi dung thu 3:
Ten: Lan
So dien thoai: 0903333333
Chon: 3
Nhap so dien thoai can tim: 0902222222
Tim thay o vi tri 1 (tinh tu 0)
An                       0902222222
Chon: 5
Ten                      So dien thoai
An                       0902222222
Lan                      0903333333
Minh                     0901111111
Chon: 6
Nhap ten can tim: Lan
Tim thay o vi tri 1 (tinh tu 0)
Lan                      0903333333
Chon: 7
Ten: Hoa
So dien thoai: 0904444444
Vi tri chen (0..3): 1
Da them nguoi dung
Chon: 8
Nhap so dien thoai can xoa: 0901111111
Da xoa nguoi dung
Chon: 2
Ten                      So dien thoai
An                       0902222222
Hoa                      0904444444
Lan                      0903333333
Chon: 0
```

Tìm nhị phân theo tên chỉ đúng khi danh sách đã được sắp xếp theo tên (chức năng 5).

### Bài TK2

```
1. Them sinh vien
2. Tim sinh vien theo MaSV
3. Xoa sinh vien theo MaSV
4. Hien thi danh sach (MaSV tang dan)
5. Kiem tra tinh chat cay BST
0. Thoat
Chon: 1
Ma sinh vien: SV02
Ten sinh vien: Binh
Diem trung binh: 7.5
Da them sinh vien
Chon: 1
Ma sinh vien: SV01
Ten sinh vien: Chi
Diem trung binh: 6.8
Da them sinh vien
Chon: 1
Ma sinh vien: SV03
Ten sinh vien: An
Diem trung binh: 8.2
Da them sinh vien
Chon: 1
Ma sinh vien: SV03
Ten sinh vien: Hoa
Diem trung binh: 9
Ma sinh vien SV03 da ton tai
Chon: 4
MaSV      Ten                      DiemTB
SV01      Chi                      6.80
SV02      Binh                     7.50
SV03      An                       8.20
Chon: 2
Nhap MaSV can tim: SV02
MaSV      Ten                      DiemTB
SV02      Binh                     7.50
Chon: 3
Nhap MaSV can xoa: SV02
Da xoa sinh vien SV02
Chon: 4
MaSV      Ten                      DiemTB
SV01      Chi                      6.80
SV03      An                       8.20
Chon: 5
Cay thoa tinh chat BST
Chon: 0
```

Khi xóa nút có hai con, chương trình thay bằng nút nhỏ nhất của cây con phải (nút kế vị). Mã sinh viên trùng sẽ không được thêm vào cây.
