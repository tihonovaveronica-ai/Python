#Задача 7.16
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
    print("Подходящие строки: ")
    num,res=0,0
    for i in stroki:
        num+=1
        chisla=[int(x) for x in i if x.isdecimal()]
        if len(chisla)>0 and (all(chisla[n]>=chisla[n+1] for n in range(len(chisla)-1)) or all(chisla[n]<=chisla[n+1] for n in range(len(chisla)-1))) :
            print(f"Строка {num}: {i}")
            res+=1
    if res==0:
        print("Подходящих строк нет.")

n=vv_ch("Введите кол-во строк: ")
res(n)
