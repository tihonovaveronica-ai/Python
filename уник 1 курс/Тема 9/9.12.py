from datetime import datetime,time
#Задача 9.12
def vv_datetime(name):
    #для получения даты и времени с проверкой
    while True:
        s=input(name)
        try:
            return datetime.strptime(s.strip(),"%d.%m.%Y %H:%M")
        except ValueError:
            print("Ошибка. Введите дату и время в формате ДД.ММ.ГГГГ ЧЧ:ММ.")
def res():
    dt=vv_datetime("Введите дату и время (ДД.ММ.ГГГГ ЧЧ:ММ): ")
    schedule = {
    0: None,
    1: (time(9, 0),  time(21, 0)),
    2: (time(9, 0),  time(21, 0)),
    3: (time(9, 0),  time(21, 0)),
    4: (time(9, 0),  time(21, 0)),
    5: (time(10, 0), time(21, 0)),
    6: (time(10, 0), time(18, 0)) }
    hours=schedule.get(dt.weekday())
    if hours is None:
        print("Музей не работает. ")
        return
    start,finish=hours
    timen=dt.time()
    if timen>=finish or timen<start:
        print("Музей не работает. ")
        return
    finmin=finish.hour*60+finish.minute
    nowmin=timen.hour*60+timen.minute
    close=finmin-nowmin
    h,m=divmod(close,60)
    print(f"До конца работы музея осталось {h:02d}:{m:02d}")

res()