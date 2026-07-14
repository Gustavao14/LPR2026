#include <iostream> 
#include <string>
using namespace std;
struct heroi
    {
     string nome;
     int poder;
     int pontuacao;
    };

       
            void cadastrarheroi(heroi Heroi[]){
                for (int i = 0; i<5; i++){
                cout << "cadastro de heroi" << i+1<< endl;
                cout << "nome do heroi";
                cin >> Heroi[i].nome;
                cout << "poder do heroi";
                cin >> Heroi[i].poder;
                cout << "pontuacao do heroi";
                cin >> Heroi[i].pontuacao;
            }
        }
        void selecionaraequipe(heroi Heroi[]){
            heroi equipe [3];
            int opcao;
            for (int i = 0; i<5; i++){
                cout << i+1 << Heroi[i].nome << "poder" << Heroi[i].poder << "pontuacao" << Heroi[i].pontuacao << endl;
            }
            for (int i = 0; i<3; i++){
                cout << "digite o numero" << i+1<< "do heroi";
                cin >> opcao;
                equipe[i] = Heroi[opcao - 1];
            }
            
            for (int i = 0; i<3; i++){
                cout << "nome do heroi" << equipe[i].nome << endl;
                cout << "poder" << equipe[i].poder<< endl;
                cout << "pontuacao" << equipe[i].pontuacao << endl;
                cout << endl;
            }
        }