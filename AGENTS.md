# OBSStudioControl — Instruções de Desenvolvimento para o Codex

## 1. Visão geral do projeto

OBSStudioControl é um plugin para SimHub desenvolvido em C# e direcionado ao .NET Framework 4.8.

Seu objetivo é integrar o SimHub ao OBS Studio por meio do OBS WebSocket 5.x.

O projeto atualmente possui funcionalidades como:

- conexão e autenticação com o OBS WebSocket;
- controle de cenas;
- Scene Slots;
- controle de streaming;
- controle de gravação;
- monitoramento de estatísticas do OBS;
- SimHub Actions;
- SimHub Properties;
- interface de configuração em WPF;
- localização em inglês e português do Brasil.

O projeto existente é funcional e foi desenvolvido de forma incremental.

Preservar o comportamento já existente e funcional é uma prioridade.

---

## 2. Princípio fundamental de desenvolvimento

Faça a menor alteração necessária para cumprir a tarefa solicitada.

Não realize refatorações, limpezas, modernizações, renomeações, reorganizações ou mudanças arquiteturais que não façam parte da tarefa solicitada.

Código existente que pareça redundante, incomum, antigo ou potencialmente obsoleto não deve ser removido apenas porque existe uma implementação aparentemente mais limpa.

Caso encontre algo assim, informe separadamente em vez de alterá-lo.

---

## 3. Arquitetura existente

Respeite a separação arquitetural atual.

A estrutura principal do projeto é:

```text
OBSStudioControl/
├── Diagnostics/
├── Localization/
├── OBS/
│   ├── Events/
│   ├── Models/
│   ├── Monitoring/
│   ├── Requests/
│   ├── Responses/
│   ├── OBSClient.cs
│   └── OBSProtocol.cs
├── Properties/
├── Scenes/
├── Settings/
├── SimHub/
│   ├── Actions/
│   └── Properties/
├── UI/
│   └── Dialogs/
├── OBSStudioControl.csproj
├── packages.config
├── Plugin.cs
└── AGENTS.md
```

Não reorganize essa estrutura sem solicitação explícita.

---

## 4. Plugin.cs

`Plugin.cs` é a raiz de composição e o coordenador do ciclo de vida do plugin.

Suas responsabilidades incluem:

- metadados do plugin reconhecidos pelo SimHub;
- inicialização e encerramento do plugin;
- carregamento e salvamento das configurações;
- inicialização dos componentes compartilhados;
- inicialização da localização;
- criação do cliente OBS;
- criação do Scene Slot Manager;
- criação e inicialização dos handlers responsáveis pelo registro das SimHub Actions e SimHub Properties;
- fornecimento do controle WPF de configurações;
- coordenação de eventos de alto nível relacionados ao ciclo de vida.

Não mova lógica específica de funcionalidades do OBS para `Plugin.cs`.

Não transforme `Plugin.cs` em uma classe genérica contendo implementação de funcionalidades.

Novas funcionalidades relacionadas ao OBS devem normalmente ser implementadas nos componentes apropriados dentro de `OBS/`.

---

## 5. OBSClient

`OBS/OBSClient.cs` é responsável principalmente pela conexão e pela camada de transporte com o OBS.

Suas responsabilidades incluem:

- `ClientWebSocket`;
- conexão e desconexão;
- envio de mensagens WebSocket;
- recebimento de mensagens WebSocket;
- manutenção do estado da conexão;
- encaminhamento das mensagens para `OBSProtocol`;
- exposição dos eventos do protocolo aos demais componentes;
- gerenciamento do comportamento de polling/timers já existente.

Não mova construção de requests ou parsing de JSON específico do protocolo OBS para `OBSClient` quando essa responsabilidade pertencer a `OBSProtocol`, Requests, Responses ou Events.

Preserve a separação existente entre transporte e protocolo.

No código atual:

- `OBSClient.Connected` indica que o WebSocket foi aberto;
- `OBSProtocol.Identified` indica que a negociação do protocolo OBS foi concluída e que o protocolo está pronto para aceitar comandos.

Preserve essa distinção, salvo solicitação explícita.

---

## 6. OBSProtocol

`OBS/OBSProtocol.cs` é responsável pela semântica do protocolo OBS WebSocket.

Suas responsabilidades incluem:

- processamento dos operation codes do OBS WebSocket;
- negociação Hello / Identify / Identified;
- autenticação;
- despacho de requests;
- processamento de responses;
- processamento de eventos do OBS;
- conversão das mensagens do protocolo em eventos tipados do plugin.

O comportamento do protocolo deve permanecer centralizado aqui.

Não duplique parsing do protocolo na UI, em `Plugin.cs`, Actions, Properties ou outros componentes não relacionados.

---

## 7. Requests

Os comandos enviados ao OBS são organizados em:

`OBS/Requests/`

As Requests são separadas por domínio funcional.

Exemplos:

- `SceneRequests.cs`
- `StreamRequests.cs`
- `RecordingRequests.cs`
- `StatsRequests.cs`

Ao adicionar uma nova request:

1. identifique o domínio funcional apropriado;
2. siga o padrão de implementação já existente;
3. adicione-a ao arquivo de domínio existente quando apropriado;
4. crie um novo arquivo de domínio apenas quando a funcionalidade representar uma área realmente distinta;
5. mantenha a construção da request fora da UI.

Não introduza uma nova arquitetura de Requests quando a existente for suficiente.

---

## 8. Responses

As respostas das requests do OBS são organizadas em:

`OBS/Responses/`

Modelos tipados de resposta e handlers devem permanecer separados conforme a arquitetura existente.

Ao implementar uma nova response:

1. examine a response existente mais semelhante;
2. siga o mesmo padrão de parsing;
3. utilize objetos de resposta tipados quando consistente com o código existente;
4. encaminhe o resultado por `OBSProtocol`;
5. exponha o estado significativo por `OBSClient` quando necessário.

Não faça parsing direto de responses JSON do OBS dentro da UI.

---

## 9. Events

Os eventos do OBS são organizados em:

`OBS/Events/`

Os domínios existentes incluem cenas, streaming e gravação.

Ao implementar suporte para um novo evento do OBS:

1. examine a implementação existente mais semelhante;
2. siga o mesmo padrão de DTO/parser/event;
3. processe o evento OBS em `OBSProtocol`;
4. exponha um evento semântico por `OBSClient` quando outros componentes precisarem consumi-lo.

Não crie arquiteturas paralelas para processamento de eventos.

---

## 10. Padrão para implementação de novas funcionalidades

Antes de implementar uma nova funcionalidade, localize primeiro a funcionalidade existente mais semelhante e compreenda todo o seu fluxo de implementação.

Exemplos:

- novo controle de output → examine Streaming e Recording;
- novo evento do OBS → examine Events existentes;
- nova SimHub Action → examine `SimHubActionHandler`;
- nova SimHub Property → examine `SimHubPropertyHandler`;
- nova configuração persistente → examine Settings e a persistência existente;
- novo comportamento relacionado a cenas → examine `SceneSlotManager`.

Prefira consistência com o projeto existente em vez de introduzir um padrão diferente apenas por considerá-lo teoricamente melhor.

---

## 11. SceneSlotManager

`Scenes/SceneSlotManager.cs` é responsável pelo comportamento dos Scene Slots.

A lógica dos Scene Slots deve permanecer centralizada nele quando apropriado.

O manager atualmente coordena:

- oito Scene Slots configuráveis;
- disponibilidade das cenas;
- prevenção de atribuições duplicadas;
- mapeamento entre cenas e slots;
- armazenamento e validação da lista de cenas disponíveis fornecida pelo `Plugin`, após recebimento pelo `OBSClient`.

Não duplique na UI ou nas SimHub Actions lógica de validação ou disponibilidade que pertença ao `SceneSlotManager`.

`SceneSlotManager` não se comunica diretamente com o OBS.

A coordenação entre `OBSClient` e `SceneSlotManager` ocorre em `Plugin.cs`, que encaminha a lista de cenas disponíveis e limpa essa disponibilidade quando necessário.

---

## 12. SimHub Actions

As SimHub Actions são implementadas em:

`SimHub/Actions/`

Os nomes canônicos pertencem a:

`ActionNames.cs`

O registro e a execução pertencem a:

`SimHubActionHandler.cs`

Ao adicionar Actions:

- siga a convenção de nomes existente;
- preserve as Actions existentes;
- utilize o último estado autoritativo recebido do OBS, por responses ou events, em vez de inferir o estado a partir de textos, botões ou outros elementos visuais da UI;
- não implemente diretamente o protocolo OBS no Action Handler;
- encaminhe operações do OBS através de `OBSClient`.

Não renomeie Actions existentes sem autorização explícita, pois dashboards, controles, perfis ou configurações externas do SimHub podem depender desses nomes.

---

## 13. SimHub Properties

As SimHub Properties são implementadas em:

`SimHub/Properties/`

Os nomes canônicos pertencem a:

`PropertyNames.cs`

O registro e a atualização de estado pertencem a:

`SimHubPropertyHandler.cs`

Ao adicionar Properties:

- siga a convenção de nomes existente;
- inicialize-as com valores padrão apropriados;
- atualize-as a partir do estado autoritativo do OBS;
- redefina-as adequadamente quando o OBS for desconectado.

Não renomeie Properties existentes sem autorização explícita, pois dashboards e configurações externas do SimHub podem depender desses nomes.

---

## 14. Settings

As configurações persistentes do plugin são representadas por:

`Settings/OBSStudioControlSettings.cs`

A persistência utiliza a infraestrutura de configurações do SimHub já existente.

Não introduza outro mecanismo de armazenamento de configurações sem solicitação explícita.

Ao adicionar uma configuração persistente:

1. adicione-a ao modelo de Settings existente;
2. forneça um valor padrão seguro;
3. preserve compatibilidade com configurações já salvas;
4. utilize o ciclo de save/load existente.

Não quebre configurações anteriormente salvas pelo usuário.

Atualmente, o modelo persistido contém somente:

- o idioma selecionado;
- os oito Scene Slots.

As configurações de conexão, monitoramento e estado visual da UI não são persistidas atualmente.

Não altere esse escopo sem que a tarefa solicite persistência adicional.

---

## 15. Interface WPF

A interface principal de configurações é:

- `UI/PluginSettings.xaml`
- `UI/PluginSettings.xaml.cs`

Diálogos pertencem a:

`UI/Dialogs/`

A UI existente é funcional e deve ser alterada de forma conservadora.

Não:

- redesenhe a interface sem solicitação;
- altere controles não relacionados ao implementar uma funcionalidade;
- mova lógica de negócio/protocolo para a UI;
- remova controles funcionais;
- altere nomes de controles desnecessariamente.

Eventos do OBS e timers podem executar fora da thread da interface WPF.

Siga o padrão de `Dispatcher` já existente ao atualizar controles WPF a partir de eventos assíncronos.

---

## 16. Segurança nas alterações da UI

Alterações em `PluginSettings.xaml` e `PluginSettings.xaml.cs` exigem cuidado especial.

Não substitua a interface inteira para realizar uma pequena alteração.

Prefira modificações pontuais.

Antes de realizar alterações significativas na UI:

1. compreenda a estrutura XAML atual;
2. identifique as dependências existentes no code-behind;
3. preserve os nomes dos controles existentes, salvo quando a alteração for necessária;
4. verifique se todos os controles referenciados continuam existindo;
5. verifique a ordem de inicialização;
6. evite introduzir `NullReferenceException` durante a inicialização do WPF.

Não realize limpeza ampla da UI como parte de uma tarefa não relacionada.

---

## 17. Localização

A localização é implementada através de:

- `Localization/LocalizationManager.cs`
- `Localization/Resources/Strings_enUS.resx`
- `Localization/Resources/Strings_ptBR.resx`

O comportamento atual suporta:

- System;
- English (`en-US`);
- Português do Brasil (`pt-BR`).

O inglês é o idioma de fallback.

A localização atual é parcial.

No estado atual do projeto:

- apenas alguns títulos da interface utilizam `LocalizationManager`;
- muitos controles, estados, botões e mensagens permanecem definidos diretamente em inglês.

Não presuma que toda a UI já esteja localizada.

Não amplie o escopo da localização durante uma tarefa não relacionada.

Para novos textos visíveis ao usuário, prefira a arquitetura de localização existente quando a funcionalidade ao redor estiver localizada.

Ao adicionar uma chave de localização:

- mantenha a mesma chave nos dois arquivos de recursos;
- forneça os valores em inglês e português do Brasil;
- preserve o comportamento de fallback.

Não edite manualmente código de recursos gerado automaticamente, salvo quando realmente exigido pelo fluxo existente.

Em especial, trate:

`Strings_enUS.Designer.cs`

como código gerado e evite modificações manuais, salvo necessidade explícita.

---

## 18. Logging e mensagens de diagnóstico

Os logs existentes são importantes para desenvolvimento, diagnóstico e suporte técnico.

Preserve os logs existentes de comunicação e estado do OBS.

Não remova logging apenas para reduzir a quantidade de saída.

Novas funcionalidades do OBS devem fornecer logging consistente com funcionalidades semelhantes existentes.

Etapas importantes devem continuar diagnosticáveis, incluindo:

* conexão;
* Hello / Identify / Identified;
* requests enviadas;
* responses das requests;
* eventos do OBS;
* mudanças de estado;
* erros.

### Idioma dos logs

Logs e mensagens destinadas exclusivamente a diagnóstico técnico não fazem parte do sistema de localização da interface.

**Todos os logs e mensagens de diagnóstico devem permanecer em inglês, independentemente do idioma selecionado pelo usuário.**

Ao implementar ou ampliar o sistema de localização:

* não crie chaves de localização para mensagens de log;
* não traduza logs existentes;
* não faça o idioma selecionado na UI afetar a saída dos logs;
* não altere textos de logs apenas para acompanhar alterações de tradução da interface.

Ao analisar textos hardcoded em inglês, diferencie claramente:

* textos pertencentes à interface e visíveis ao usuário;
* mensagens destinadas exclusivamente ao log ou diagnóstico.

Mensagens, avisos ou erros apresentados diretamente como parte da interface devem utilizar o sistema de localização quando aplicável.

Mensagens destinadas exclusivamente ao painel de log ou diagnóstico técnico devem permanecer em inglês.

Portanto, a regra do projeto é:

**UI = localizada conforme o idioma selecionado.**

**Logs e diagnóstico = sempre em inglês.**

### Informações sensíveis

Nunca exponha informações sensíveis, como a senha do OBS, nos logs.

Trate também tokens, respostas de autenticação e outros valores derivados como informações potencialmente sensíveis.

Observe que o código atual registra mensagens JSON enviadas, incluindo o payload de `Identify`. Esse comportamento existente não deve ser removido ou alterado automaticamente fora de uma tarefa específica de logging ou segurança.

Se identificar exposição potencial de material sensível nos logs, reporte a condição separadamente em vez de alterar o comportamento por conta própria.

---

## 19. Dependências

Não adicione pacotes NuGet ou bibliotecas externas sem autorização explícita.

Prefira:

- dependências já existentes no projeto;
- APIs do .NET Framework;
- uso existente do Newtonsoft.Json;
- APIs existentes do SimHub.

Se uma nova dependência parecer necessária, pare e explique:

- por que ela é necessária;
- qual problema resolve;
- quais alternativas existem utilizando as dependências atuais.

Aguarde autorização antes de adicioná-la.

---

## 20. Compatibilidade

Mantenha compatibilidade com:

- .NET Framework 4.8;
- SimHub Plugin SDK atualmente utilizado pelo projeto;
- OBS WebSocket 5.x;
- modelo WPF existente.

Não migre o projeto para:

- .NET Core;
- .NET 5+;
- .NET 6+;
- .NET 8+;
- outro framework de interface.

Não substitua APIs funcionais apenas porque existem alternativas mais modernas.

---

## 21. Contratos existentes

Trate nomes utilizados por sistemas externos como sensíveis à compatibilidade.

Isso inclui:

- nomes das SimHub Actions;
- nomes das SimHub Properties;
- chaves de configurações;
- valores de estado relacionados ao OBS;
- chaves de localização já utilizadas;
- estrutura das configurações persistidas.

Não renomeie ou remova esses contratos sem autorização explícita.

---

## 22. Arquivos gerados e artefatos de compilação

Não trate artefatos de compilação como código-fonte.

Normalmente não modifique nem inclua alterações provenientes de:

- `bin/`
- `obj/`

Não edite manualmente arquivos gerados, salvo quando a tarefa especificamente exigir.

Não utilize outputs de compilação como fonte autoritativa quando os arquivos-fonte correspondentes existirem.

---

## 23. Diagnostics

`Diagnostics/ApiScanner.cs` é uma ferramenta auxiliar de desenvolvimento/diagnóstico.

Atualmente não faz parte do fluxo normal de execução.

Não ative, remova ou integre ferramentas de diagnóstico ao fluxo de produção sem solicitação explícita.

---

## 24. Código funcional tem prioridade

O projeto contém funcionalidades que já foram testadas durante o desenvolvimento incremental.

Uma implementação funcional tem prioridade sobre melhorias estilísticas.

Não altere comportamento funcional apenas porque:

- outro padrão parece mais limpo;
- o código poderia ser menor;
- existe uma API mais nova;
- alguma duplicação poderia teoricamente ser eliminada;
- outra arquitetura parece preferível.

Melhorias podem ser sugeridas separadamente, mas não devem ser implementadas sem autorização.

---

## 25. Código suspeito ou legado

Se encontrar código que pareça:

- não utilizado;
- duplicado;
- obsoleto;
- legado;
- inalcançável;
- inconsistente com a arquitetura atual;

não o remova nem reescreva automaticamente.

Em vez disso:

1. identifique-o;
2. explique por que parece desnecessário;
3. verifique se existem referências;
4. informe a descoberta;
5. deixe-o inalterado, salvo se sua remoção fizer parte da tarefa solicitada.

Isso é especialmente importante porque alguns trechos podem ter permanecido intencionalmente após trabalhos anteriores de debugging ou compatibilidade.

---

## 26. Controle de escopo

Toda tarefa possui um escopo definido.

Permaneça dentro desse escopo.

Se, durante a implementação, encontrar outro problema que não seja necessário resolver para concluir a tarefa:

- informe o problema;
- não o corrija automaticamente.

Corrija automaticamente apenas erros causados pelas alterações da tarefa atual.

Se um problema preexistente ou fora do escopo impedir a implementação, compilação ou validação:

1. identifique o bloqueio;
2. explique claramente o problema;
3. não modifique componentes não relacionados sem autorização.

Ajustes adicionais estritamente mecânicos e inevitáveis podem ser feitos somente quando:

- não alterarem comportamento;
- não alterarem arquitetura;
- forem necessários diretamente para concluir a tarefa atual;
- forem informados explicitamente no relatório final.

---

## 27. Antes de editar

Antes de modificar código para uma funcionalidade solicitada:

1. examine os arquivos relevantes;
2. identifique a implementação existente mais semelhante;
3. compreenda as dependências e o fluxo de eventos;
4. determine o menor conjunto de arquivos que precisa ser alterado;
5. preserve a arquitetura e as convenções de nomes existentes.

Não comece criando uma nova abstração antes de verificar se alguma existente já atende à necessidade.

---

## 28. Durante a edição

Durante a implementação:

- mantenha as alterações focadas;
- preserve o comportamento existente;
- preserve os logs;
- preserve o comportamento de localização;
- preserve os contratos do SimHub;
- evite alterações de formatação não relacionadas;
- evite mudanças massivas de espaços em branco;
- evite renomear símbolos não relacionados;
- evite mover arquivos desnecessariamente.

O diff deve conter principalmente alterações diretamente relacionadas à tarefa solicitada.

---

## 29. Compilação e validação

Após alterações no código, compile o projeto sempre que o ambiente permitir.

A compilação faz parte da tarefa.

Se a compilação falhar:

1. determine se a falha foi introduzida pelas alterações atuais;
2. corrija erros causados pelas alterações atuais;
3. não modifique áreas não relacionadas apenas para eliminar erros preexistentes.

Se não for possível compilar devido a limitações do ambiente, informe isso claramente.

Não declare que a compilação foi bem-sucedida se ela não tiver sido realmente executada com sucesso.

---

## 30. Validação em runtime

Compilar com sucesso não garante funcionamento correto dentro do SimHub ou OBS Studio.

Não declare uma funcionalidade como totalmente testada se ela não tiver sido realmente exercitada no ambiente correspondente.

Diferencie claramente:

- código implementado;
- compilação bem-sucedida;
- validação estática realizada;
- teste em runtime necessário;
- teste em runtime concluído.

Quando o teste precisar ser realizado manualmente no SimHub/OBS, forneça um procedimento de teste conciso.

---

## 31. Relatório após alterações

Ao final de cada tarefa de implementação, informe:

### Arquivos criados

Liste todos os arquivos novos.

### Arquivos modificados

Liste todos os arquivos-fonte modificados.

### Comportamento alterado

Explique brevemente o que mudou do ponto de vista do usuário.

### Status da compilação

Informe se a compilação foi executada e se foi concluída com sucesso.

### Validação em runtime

Informe se ainda é necessário realizar testes no SimHub/OBS.

### Observações adicionais

Informe problemas relevantes encontrados fora do escopo solicitado, sem modificá-los automaticamente.

Não omita alterações incidentais.

---

## 32. Git e segurança das alterações

Assuma que controle de versão pode ser utilizado para revisar e reverter alterações.

Mantenha os diffs conceitualmente focados.

Não misture implementação de funcionalidades com limpeza não relacionada.

Não reverta nem sobrescreva alterações do usuário fora do escopo da tarefa.

Se um arquivo contiver alterações que pareçam ter sido realizadas externamente enquanto a tarefa estiver em andamento, não as sobrescreva cegamente.

Leia novamente o arquivo e preserve alterações não relacionadas realizadas pelo usuário.

---

## 33. Edição concorrente

O projeto pode permanecer aberto no Visual Studio enquanto alterações estiverem sendo realizadas.

Portanto, arquivos podem mudar externamente durante uma tarefa.

Antes de gravar um arquivo que tenha sido analisado anteriormente, verifique se o conteúdo relevante não foi alterado inesperadamente.

Nunca sobrescreva alterações mais recentes do usuário apenas porque uma versão anterior do arquivo foi lida.

---

## 34. Alterações destrutivas

Não realize operações destrutivas sem autorização explícita.

Isso inclui:

- excluir arquivos-fonte;
- excluir funcionalidades;
- resetar estado do Git;
- descartar alterações do usuário;
- reescrever grandes partes do projeto;
- substituir a interface completa;
- alterar a arquitetura ou framework do projeto.

Se uma operação destrutiva parecer necessária, explique primeiro e aguarde autorização.

---

## 35. Comunicação

Quando um requisito for ambíguo e interpretações diferentes puderem alterar materialmente a implementação, pergunte antes de tomar uma decisão arquitetural.

Para pequenos detalhes de implementação claramente indicados pelos padrões existentes, siga o padrão atual em vez de interromper a tarefa desnecessariamente.

A leitura ou releitura do `AGENTS.md` faz parte do processo interno de trabalho e não precisa ser anunciada ao usuário. Consulte-o sempre que necessário, mas aplique suas instruções silenciosamente, sem mensagens como “vou ler o AGENTS.md”, “vou reler as instruções do projeto” ou equivalentes.

Evite narrar etapas internas triviais antes ou durante a execução da tarefa. Comunique apenas informações que sejam relevantes para:

* esclarecer requisitos;
* solicitar uma decisão necessária;
* informar um bloqueio;
* explicar uma descoberta relevante;
* apresentar o resultado da tarefa.

Ao apresentar descobertas técnicas, diferencie claramente entre:

* comportamento confirmado pelo código atual;
* inferência;
* recomendação.


---

## 36. Regra principal

Em caso de dúvida:

**Preserve a implementação existente e funcional, siga a arquitetura estabelecida, faça a menor alteração necessária, compile e informe exatamente o que foi alterado.**
