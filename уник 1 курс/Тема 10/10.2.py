import os
#задча 10.2
def vv_path_ishod(name):
    while True:
        s=input(name).strip()
        if os.path.isfile(s):
            return s
        print("Такой файл не найден, попробуйте ещё раз.")

def vv_path_fin(name):
    s=input(name).strip()
    if os.path.isdir(s):
        return s
    print("Такоая папка не найдена, попробуйте ещё раз. ")

def res(ishod,fin):
    with open(ishod,"r",encoding="utf-8") as first,\
         open(fin,"w", encoding="utf-8") as second:
        for line in first:
            if line.rstrip().endswith("?"):
                continue
            second.write(line)

ishod=vv_path_ishod("Введите путь к исходному файлу: ")
fin=vv_path_fin("Введите путь к результативному файлу: ")
res(ishod,fin)