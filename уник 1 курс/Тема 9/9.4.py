from datetime import datetime, date
#Задача 9.2
def vv_date(name):
    #для ввода даты с проверкой
    while True:
        s=input(name)
        try:
            vvod=datetime.strptime(s, "%d.%m.%Y").date()
            return vvod
        except ValueError:
            print("Ошибка. Введите дату в нужном формате. ")
def res():
    #для формиования и вывода результата
    today=date.today()
    datavvod=vv_date("Введите дату (ДД.ММ.ГГГГ): ")
    raznica=(today-datavvod).days
    if raznica>0:
        print(f"От даты {datavvod.strftime('%d.%m.%Y')} прошло {raznica} дней")
    elif raznica<0:
        print(f"До даты {datavvod.strftime('%d.%m.%Y')} осталось {abs(raznica)} дней")
    else:
        print(f"Дата {datavvod.strftime('%d.%m.%Y')} — сегодня")
res()