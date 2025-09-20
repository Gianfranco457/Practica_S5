def ejer1():
    precio_p = float(input("Ingrese el precio del producto: "))
    cod_desc = int(input("Ingrese codigo de descuento (1.estudiante 2.empleado 3.cliente frecuente): "))

    if cod_desc == 1:
        desc = precio_p * 0.15
    elif cod_desc == 2:
        desc = precio_p * 0.15
    elif cod_desc == 3:
        desc = precio_p * 0.20
    else:
        print("CODIGO INVALIDO")

    precio_f = precio_p - desc

    if (cod_desc == 1 or cod_desc == 2 or cod_desc == 3) and precio_p > 500:
        precio_f = precio_f - (precio_f * 0.05)

    print(f"Precio final: {precio_f:.2f}")


import math
def ejer2():
    nota = int(input("Ingrese una nota valida (0-20): "))

    if nota < 0 or nota > 20:
        print("ERROR")

    match nota:
        case 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10:
            print("Desaprobado")
        case 11 | 12 | 13:
            print("Regular")
        case 14 | 15 | 16 | 17:
            print("Bueno")
        case 18 | 19 | 20:
            print("Excelente")

    if nota >= 14 and nota % 2 == 0:
        print("Buen desempeño con nota par")

    if nota % 2 != 0 or nota < 11:
        print("Necesita reforzar")

    raiz = round(math.sqrt(nota), 1)
    cubo = nota ** 3

    print(f"Raíz cuadrada de la nota es: {raiz}")
    print(f"La potencia al cubo de la nota es: {cubo}")

ejer1()
