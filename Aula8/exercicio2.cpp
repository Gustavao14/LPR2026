#include <iostream> 
#include <string>
using namespace std;
 
 struct produto
    {
     string nome;
     int codigo;
     float preco;
     int quantidade;
    };

        int main() {
      produto produtos[3];
      float totalestoque = 0;
      for(int i = 0; i<3; i++){
        cout << "  produto" << i+1<<endl;
        cout << "digite o nome";
        cin >> produtos[i].nome;
        cout << "digite o codigo";
        cin >> produtos[i].codigo;
        cout << "digite o preco";
        cin >> produtos[i].preco;
        cout << "digite a quantidade";
        cin >> produtos[i].quantidade;
        cout << endl;
      }
      cout <<"Aqui esta o valor total: R$" << totalestoque << endl;
      return 0;
      }