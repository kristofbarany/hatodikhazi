def minimalis_csere_szam(s):
    s_lista = [int(i) for i in s.split(",")]  
    nulla_darabszam = s_lista.count(0)
    egy_darabszam = s_lista.count(1)    
    szukseges_csereszam = sum(s_lista[:nulla_darabszam])
    return szukseges_csereszam

s = input("Konzol bemenet\n")
print("Konzol kimenet")
print(minimalis_csere_szam(s))
