# Redirect Screen

Aplicativo para Windows 11 que envia janelas para qualquer monitor com um atalho, sem precisar arrastar.

A ideia surgiu do uso de três monitores, onde levar uma janela de uma ponta à outra é pouco prático.

## Funcionalidades

- Atalho global (padrão `Ctrl + Alt + Shift + M`), personalizável
- Escolha do monitor por mouse, setas ou teclas numéricas
- Funciona com janelas normais, maximizadas e vídeos em tela cheia
- Mapa dos monitores com posições e proporções reais
- Identificação do número de cada tela
- Temas Original, Escuro e Claro
- Roda na bandeja do sistema e pode iniciar com o Windows

## Como usar

1. Baixe o `RedirectScreen.exe` na página de **Releases**.
2. Abra o arquivo. Como ele não é assinado digitalmente, o Windows pode exibir um aviso.
3. Selecione a janela que deseja mover, aperte o atalho e escolha o monitor.

## Tecnologias

- C# e .NET 10
- WPF (XAML)
- API do Windows (`user32.dll`) via P/Invoke
- Configurações salvas em JSON

## Rodando o projeto

Requer o SDK do .NET 10.

```bash
git clone https://github.com/Wellington-VM/RedirectScreen.git
cd RedirectScreen
dotnet run
```

## Limitações conhecidas

- Janelas de programas abertos como administrador podem não se mover.
- Jogos em tela cheia exclusiva podem não se mover.

## Autor

Wellington Vinicius · [Portfólio](https://wellington-vm.github.io/Portfolio/)
