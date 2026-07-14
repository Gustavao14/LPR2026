#include <iostream> 
#include <string>
using namespace std;
struct empresa
    {
     int numero;
     int solicitante;
     int setor;
     int prioridade;
     string status;
     string descricao;
    };
    empresa chamada[10];
    int qtdchamada = 0;

    void cadastrarchamada() {

        if(qtdchamada = 10) {   
            cout << "limite de chamada atingido";
            return;
        }

        cout << "Numero de chamada:";
        cin >> chamada[qtdchamada].numero;  
        cout << "solicitante";
        cin >> chamada[qtdchamada].solicitante;
        cout << "setor";
        cin >> chamada[qtdchamada].setor;
        cout << "prioridade(1=baixa , 2=media, 3=alta)";
        cin >> chamada[qtdchamada].prioridade;


    cout << " cadastrado com sucesso!";
    }
    
    void listarchamada() {
        if (qtdchamada = 0) {
            cout << "ninguem cadastrado";
            return;
        }
        for (int i = 0; i < qtdchamada; i++) {
        cout << "Chamado: " << chamada[i].numero;
        cout << "Solicitante: " << chamada[i].solicitante << " Setor: " << chamada[i].setor;
        cout << "Prioridade: " << classificarprioridade(chamada[i].prioridade);
        cout << "Status: " << chamada[i].status;
        cout << "Descrição: " << chamada[i].descricao;
        }
    }
    string classificarprioridade(int prioridade) {
    
    if(prioridade == 1) {
            return "Baixa";
    }
    else if (prioridade == 2){
            return "Media";
    }
    else if(prioridade == 3){
            return "Alta";  
    }
    else{
            return "Invalida";
    }
}
    void atualizarstatus() {
     if (qtdchamada == 0) {
        cout << "Nenhum chamado cadastrado!";
        return;
    }
    int numprocurado;
    bool encontrado = false;

    cout << "Digite o numero do chamado que deseja atualizar: ";
    cin >> numprocurado;
    for (int i = 0; i < qtdchamada; i++) {
        if (chamada[i].numero == numprocurado){
            encontrado = true;
            int opcao;
            cout << "Chamado encontrado! Escolha o novo status:";
            cout << "1 - Em andamento\n";
            cout << "2 - Resolvido\n";
            cout << "3 - Cancelado\n";
            cout << "Opção: ";
            cin >> opcao;

            cout << "Status atual: " << chamada[i].status;
            cout << "Escolha o novo status:";
            cout << "1 - Em andamento";
            cout << "2 - Resolvido";
            cout << "3 - Cancelado";
            cout << "Opção: ";
            cin >> opcao;

            if (opcao == 1) {
                chamada[i].status = "Em andamento";
            } else if (opcao == 2) {
                chamada[i].status = "Resolvido";
            } else if (opcao == 3) {
                chamada[i].status = "Cancelado";
            } else {
                cout << "Opção inválida. O status não foi alterado.";
                return;
            }

            cout << "status atualizado para: " << chamada[i].status;
            return;
        }
    }
    if(encontrado = false){
    cout << "\n Chamado número " << numprocurado << " não foi encontrado.\n";
    }
}

    void estatisticas() {
    int aberto = 0;
    int emandamento = 0;
    int resolvido = 0;
    int cancelado = 0;
    for ( int i = 0; i < qtdchamada; i++) {

        if(chamada[i].status == "aberto"){
            aberto = aberto + 1;
        }
        else if(chamada[i].status == "em andamento"){
            emandamento = emandamento ++;
        }
        else if(chamada[i].status == "resolvido"){
            resolvido = resolvido ++;
        }
        else if(chamada[i].status == "cancelado"){
            cancelado = cancelado ++;
        }
     }
     cout << "\nChamados Abertos: " << aberto;
    cout << "\nChamados Em andamento: " << emandamento;
    cout << "\nChamados Resolvidos: " << resolvido;
    cout << "\nChamados Cancelados: " << cancelado;
    cout << "\nTotal Geral: " << qtdchamada;
    }

    int main(){
        int opcao = 0;
            
            while (opcao != 0) {
                cout << endl << "1=cadastrar chamado";
                cout << endl << "2=listar chamado";
                cout << endl << "3=atualizar status";
                 cout << endl << "4=classificar prioridade";
                cout << endl << "5=estatisticas";
                cout << endl <<"6=encerrar";
                cout << endl << "digite a opcao requerida: ";
                cin >> opcao;
                
            if(opcao == 1){
                cadastrarchamada();
            }
            if(opcao == 2){
                listarchamada();
            }
            if(opcao == 3){
                atualizarstatus();
            }
            if(opcao == 4){
                estatisticas();
            }
            if (opcao == 5) {
                cout << "programa encerrado";
                
            }
        }
   return 0;
    }