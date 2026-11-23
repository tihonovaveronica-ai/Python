#Задача 7.2
def vv_ch(name):
    #ф-ция для ввода числа с проверкой
    while True:
        n=input(name)
        try:
            nn=int(n)
            if nn>0:
                return nn
            print("Ошибка. Введите целое число больше 0.")
        except ValueError:
                print("Ошибка. Введите целое число больше 0.")

def vv_str(n):
    #ф-ция для ввода строк(без учета пустых)
    stroki = []
    for i in range(n):
        while True:
            s = input(f"Введите {i+1} строку: ")
            if s:
                stroki.append(s)
                break
            print("Ошибка. Введена пустая строка")
    return stroki

def res(n):
    #ф-ция для формирования и вывода результата 
    stroki=vv_str(n)
    print("Исходные строки: ")
    for i in range(len(stroki)):
        print(f"{i+1} строка: {stroki[i]}")
    strunic=[x for x in stroki if stroki.count(x)==1]
    print("Уникальные строки: ")
    for i in strunic:
         print(f"{stroki.index(i)+1} строка: {i}")
         
n=vv_ch("Введите количество строк: ")
res(n)