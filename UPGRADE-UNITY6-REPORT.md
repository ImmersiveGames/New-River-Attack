# Relatório — upgrade Unity 6 do River Attack

**Resultado do gate: NÃO PASSOU.** O código compila em batchmode com exit code `0`, mas a regressão básica não foi aprovada. Três cenas têm referências a prefabs importados quebradas, e o Play Mode do menu para no bootstrap do Framework porque `Active Game Application` está `None`. O upgrade não deve ser declarado concluído nem seguir para o smoke Android.

## Origem, branch e commits

- Base: `mobile/port-base` em `8ef96c9b341c1bde4b475718bf46162bf613af47`.
- Branch: `upgrade/unity-6000.6`, criada a partir dessa base; nenhum commit foi feito em `mobile/port-base`.
- Editor: Unity `6000.6.10f1` (`C:\Program Files\Unity\Hub\Editor\6000.6.10f1\Editor\Unity.exe`).
- `1eaf1e29` — `Upgrade project settings and packages to Unity 6` (172 arquivos de conversão, settings, assets serializados e UPM).
- `60bf0615` — `Fix Unity 6 API compatibility errors` (oito arquivos de código/updater; compilação batch verificada com exit code `0`).

## Framework e pacotes

O UPM resolveu o pacote Git oficial `com.immersive.framework` `v1.3.0` (tag verificada; objeto da tag `6f29ee40073d97aa8d162ef4769af7b38609a447`, commit registrado no lock `ed353f9097439568ac8a9c231a43f5e7a78ddeb9`). Foram resolvidas as dependências oficiais: Composition `v0.1.0` (`9045e3ab1be93e66f59d9bcfaf0a07093ddad7a4`), Foundation `v0.3.1` (`55d4be9533acf74806cedfff52e184384fa9a3fa`) e Logging `v0.2.4` (`fe19eff32faea98a8f1005ba060ffd1babdbcadb`). Não foi necessário inventar API ou tipo do Framework.

Não encontrei manifesto do FIRSTGAME nos locais acessíveis. Portanto, não foi possível confirmar se a referência `v1.3.0` coincide com FIRSTGAME.

| Pacote | Requisito do Framework / origem | Resolvido no projeto |
| --- | --- | --- |
| Cinemachine | `3.1.7` | `6.6.0`, builtin no Unity `6000.6.10f1` |
| Input System | `1.19.0` | `1.20.1`, registry |
| uGUI | `2.6.0` | `2.6.0`, builtin |
| URP | — | `17.6.0` |
| Post Processing | — | `3.5.4` |
| Timeline | — | `6.6.0` |
| TextMeshPro | manifesto anterior tinha `3.0.9` | entrada removida pelo upgrade do Editor; código ainda compilou após o ajuste de `OptionData` |

UPM terminou sem conflito fatal. Cinemachine `3.1.7` e Input System `1.19.0` não ficaram pinados: o Editor resolveu, respectivamente, o builtin `6.6.0` e `1.20.1`. Isso é uma diferença concreta em relação às versões esperadas pelo Framework e merece validação antes de aprovar o upgrade.

## Conversão automática e compilação

A conversão mudou `ProjectVersion.txt` para Unity `6000.6.10f1`, atualizou o manifesto/lock e migrou settings URP, qualidade, gráficos, build e serialização de materiais e metadados. Também foram atualizados namespaces/referências Cinemachine e código gerado de Input pelo API Updater.

Os três ajustes manuais ficaram restritos à compatibilidade de API já observada no spike:

- Carter: `GetInstanceID()` → `GetEntityId()` nas duas chamadas.
- Cinemachine: `m_AmplitudeGain` → `AmplitudeGain` nas quatro leituras/escritas.
- TMP: argumento de cor explícito `Color.white` no construtor de `TMP_Dropdown.OptionData`.

O batchmode final terminou com exit code `0`. A resolução inicial do pacote também registrou 14 erros `CS0246` temporários de Cinemachine antes de o assembly ficar disponível; eles desapareceram depois da resolução. A ferramenta de conversão, porém, também registrou: `Error during conversion: Unable to find assembly 'Unity.Addressables.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'.` O compile final passou, mas essa etapa de conversão do Addressables não foi confirmada como limpa.

### Vinte linhas literais de diagnóstico

As linhas abaixo vieram das fases de erro antes do compile final: sete blockers de código que foram corrigidos e treze `CS0246` temporários de Cinemachine. O log contém uma 14ª linha transitória `CS0246` para `CinemachineVirtualCameraBase` em `PanelsMenuReference.cs`; ela pertence ao mesmo bloco temporário.

```text
Assets\Carter Games\Save Manager\Code\Editor\Systems\Build Handlers\BuildHandlerResetSaveObjects.cs(52,27): error CS0619: 'Object.GetInstanceID()' is obsolete: 'Use GetEntityId instead.'
Assets\Carter Games\Save Manager\Code\Editor\Systems\Build Handlers\BuildHandlerResetSaveObjects.cs(94,63): error CS0619: 'Object.GetInstanceID()' is obsolete: 'Use GetEntityId instead.'
Assets\ImmersiveGames\CameraManagers\CameraShake.cs(41,49): error CS1061: 'CinemachineBasicMultiChannelPerlin' does not contain a definition for 'm_AmplitudeGain' and no accessible extension method 'm_AmplitudeGain' accepting a first argument of type 'CinemachineBasicMultiChannelPerlin' could be found (are you missing a using directive or an assembly reference?)
Assets\ImmersiveGames\CameraManagers\CameraShake.cs(54,53): error CS1061: 'CinemachineBasicMultiChannelPerlin' does not contain a definition for 'm_AmplitudeGain' and no accessible extension method 'm_AmplitudeGain' accepting a first argument of type 'CinemachineBasicMultiChannelPerlin' could be found (are you missing a using directive or an assembly reference?)
Assets\ImmersiveGames\CameraManagers\CameraShake.cs(59,53): error CS1061: 'CinemachineBasicMultiChannelPerlin' does not contain a definition for 'm_AmplitudeGain' and no accessible extension method 'm_AmplitudeGain' accepting a first argument of type 'CinemachineBasicMultiChannelPerlin' could be found (are you missing a using directive or an assembly reference?)
Assets\ImmersiveGames\CameraManagers\CameraShake.cs(65,49): error CS1061: 'CinemachineBasicMultiChannelPerlin' does not contain a definition for 'm_AmplitudeGain' and no accessible extension method 'm_AmplitudeGain' accepting a first argument of type 'CinemachineBasicMultiChannelPerlin' could be found (are you missing a using directive or an assembly reference?)
Assets\ImmersiveGames\MenuManagers\UI\UIDropDown.cs(54,42): error CS7036: There is no argument given that corresponds to the required parameter 'color' of 'TMP_Dropdown.OptionData.OptionData(string, Sprite, Color)'
Assets\ImmersiveGames\CameraManagers\CameraManager.cs(1,7): error CS0246: The type or namespace name 'Cinemachine' could not be found (are you missing a using directive or an assembly reference?)
Assets\ImmersiveGames\CameraManagers\CameraMaster.cs(1,7): error CS0246: The type or namespace name 'Cinemachine' could not be found (are you missing a using directive or an assembly reference?)
Assets\ImmersiveGames\CameraManagers\CameraShake.cs(1,7): error CS0246: The type or namespace name 'Cinemachine' could not be found (are you missing a using directive or an assembly reference?)
Assets\ImmersiveGames\MenuManagers\PanelsMenuReference.cs(2,7): error CS0246: The type or namespace name 'Cinemachine' could not be found (are you missing a using directive or an assembly reference?)
Assets\ImmersiveGames\TimelineManagers\Abstracts\AnimationsMaster.cs(1,7): error CS0246: The type or namespace name 'Cinemachine' could not be found (are you missing a using directive or an assembly reference?)
Assets\ImmersiveGames\CameraManagers\CameraManager.cs(9,16): error CS0246: The type or namespace name 'CinemachineVirtualCamera' could not be found (are you missing a using directive or an assembly reference?)
Assets\ImmersiveGames\CameraManagers\CameraManager.cs(11,24): error CS0246: The type or namespace name 'CinemachineVirtualCamera' could not be found (are you missing a using directive or an assembly reference?)
Assets\ImmersiveGames\CameraManagers\CameraManager.cs(12,24): error CS0246: The type or namespace name 'CinemachineVirtualCamera' could not be found (are you missing a using directive or an assembly reference?)
Assets\ImmersiveGames\CameraManagers\CameraMaster.cs(10,24): error CS0246: The type or namespace name 'CinemachineVirtualCamera' could not be found (are you missing a using directive or an assembly reference?)
Assets\ImmersiveGames\CameraManagers\CameraShake.cs(6,30): error CS0246: The type or namespace name 'CinemachineVirtualCamera' could not be found (are you missing a using directive or an assembly reference?)
Assets\ImmersiveGames\CameraManagers\CameraShake.cs(11,17): error CS0246: The type or namespace name 'CinemachineVirtualCamera' could not be found (are you missing a using directive or an assembly reference?)
Assets\ImmersiveGames\CameraManagers\CameraShake.cs(12,17): error CS0246: The type or namespace name 'CinemachineBasicMultiChannelPerlin' could not be found (are you missing a using directive or an assembly reference?)
Assets\ImmersiveGames\TimelineManagers\Abstracts\AnimationsMaster.cs(14,19): error CS0246: The type or namespace name 'CinemachineVirtualCamera' could not be found (are you missing a using directive or an assembly reference?)
```

### Erros e warnings por origem

| Origem | Resultado medido |
| --- | --- |
| URP | Sem erro de compilação identificado. Migrou para `17.6.0`; visual em Play Mode não aprovado. |
| Cinemachine | Quatro erros `m_AmplitudeGain` corrigidos; namespace/tipos `CS0246` temporários durante UPM; restam warnings de `CinemachineVirtualCamera` obsoleta. Resolvido como builtin `6.6.0`, embora Framework peça `3.1.7`. |
| Input System | Sem erro de compilação observado; `1.20.1` em vez de `1.19.0`. |
| TMP/uGUI | Um `CS7036` no construtor de `OptionData`, corrigido com `Color.white`; uGUI `2.6.0`. |
| Post Processing | Sem erro de compilação atribuído; `3.5.4`. |
| DOTween | Sem erro de compilação. `DOTween.dll.meta` e `DOTweenEditor.dll.meta` avisam que `PluginImporter` está serializado como versão 1, abaixo do mínimo 2. |
| Carter | Dois `CS0619` corrigidos; warning `UAC0005` sobre `AppDomain.GetAssemblies()`. |
| Código próprio | Sem outros blockers após os ajustes mecânicos. `UAC1009` aponta `IEnumerable<StatisticItemData>` como tipo não suportado pelo serializador. Também há warnings de APIs Unity obsoletas, incluindo `FindObjectOfType`. |
| Facepunch / Steam | Nenhum erro de compile atribuído a Facepunch nos logs. Inicialização Steam não foi testada porque o bootstrap falha antes da regressão. |
| Framework | Pacote e dependências resolveram. Em Play Mode, bootstrap informa que não há Active Game Application configurado; nenhuma API/tipo foi inventado para contornar isso. |
| Addressables | O format converter não encontrou `Unity.Addressables.Editor`; compile final ainda terminou com código 0. |

## Cenas e Play Mode

As cinco cenas habilitadas no build abriram em Edit Mode. O audit encontrou `missingScripts=0` nas cinco, mas **11 instâncias MissingAsset/Missing Prefab em três cenas**, correspondentes a sete referências de origem `.blend` quebradas.

| Cena | Abriu em Edit Mode | Scripts ausentes | Instâncias de prefab ausentes |
| --- | --- | ---: | ---: |
| `MenuInicialNovo` | Sim | 0 | 2: `Airport` e um placeholder |
| `BriefingRoom` | Sim | 0 | 8: `General_GPX`, placeholder, `Barco_Transporte` ×2, `Barco_Hibrido` ×2, `Helicopter_M2`, `Helicopter` |
| `MissionHUB` | Sim | 0 | 0 |
| `GamePlayNovo` | Sim | 0 | 0 |
| `EndGameCredits` | Sim | 0 | 1: `Forest_Bridge` |

Os sete arquivos `.blend` existem e mantêm os GUIDs citados pelas cenas, mas todos ficaram como `UnityEditor.DefaultAsset` após reimport. O log do importador diz `Blender could not be found.` Não havia `blender.exe` no PATH nem a pasta padrão `C:\Program Files\Blender Foundation`. O relink, portanto, falhou. Não reconstruí cenas nem prefabs: o passo exige reportar antes de reconstrução manual.

O Play Mode foi tentado em `MenuInicialNovo`; o Framework trocou a cena por `FrameworkPlayModeBootstrap`, a Game View ficou preta (`No cameras rendering`) e o Console registrou:

```text
[ERROR][Immersive.Framework][ImmersiveFrameworkBootstrap] Boot failed. reason='Active Game Application is missing. Assign one in Project Settings > Immersive Framework'.
```

Em Project Settings, `Active Game Application` estava `None` e o estado `Not configured`. Criar/atribuir esse asset é uma decisão de configuração do dono; não foi feito. As outras quatro cenas foram auditadas em Edit Mode, mas não rodaram em Play Mode porque o bootstrap de projeto está bloqueado. Assim, navegação menu → missão, gameplay, leitura/escrita do save Carter e inicialização Steam continuam sem regressão básica.

## Estimativa e recomendação

A conversão de projeto/UPM e compilação estão medidas e resolvidas; os riscos restantes são importação de modelos e configuração do bootstrap. Estimo **4–8 dias de engenharia para chegar à regressão básica**, a partir do momento em que houver decisão sobre Blender/reconstrução e um Game Application asset válido. A faixa considera os **3–5 dias** do spike caso o relink funcione com o importador disponível, mais **1–3 dias** caso os modelos exijam reconstrução manual; o tempo de espera por dono/ferramenta externa fica fora da conta.

Recomendação: manter a branch isolada e não integrar nem iniciar o smoke Android. Primeiro disponibilizar Blender compatível e repetir o relink dos sete assets; se falhar, pedir decisão antes de reconstruir. Depois, o dono deve indicar/configurar o Game Application do Framework. Só então executar Play Mode nas cinco cenas e a regressão menu, missão, save e Steam.

## Logs e artefatos

Logs completos locais, não versionados por serem outputs gerados:

- `Logs/unity6-conversion.log`
- `Logs/unity6-framework-resolution-elevated.log`
- `Logs/unity6-after-api-fixes.log` (compile final, inclui warnings e erros transitórios do import)
- `Logs/unity6-scene-relink-audit-batch.log`
- `Logs/unity6-scene-relink-audit.txt`

Os assets locais gerados pelo Editor/Framework (`Assets/DefaultVolumeProfile.asset`, `Assets/_Project/Settings/ImmersiveFramework/...` e novos settings Unity em `ProjectSettings`) não foram incluídos nos commits. A tarefa original foi restaurada no worktree e também não foi commitada.

## Atualização — Fase 2 (22/12/2026)

**Estado após a revisão da Fase 2:** a Fase 2A ainda não está verificada; a Fase 2B foi investigada no pacote instalado; o gate continua **NÃO PASSOU**. Não criei assets do Framework, não alterei Game Application, cenas ou navegação, e não rodei a Fase 2C.

### Fase 2A — Blender encontrado; reimport ainda bloqueado

O Blender instalado pelo dono foi encontrado em `D:/Program Files (x86)/Steam/steamapps/common/Blender/blender.exe`; a saída do executável informa versão **5.3.1**. A cópia descartável foi criada em `_phase2a-project-copy`, sem `Library`, `Temp`, `UserSettings` ou `.git`, e recebeu uma tentativa de importação síncrona dos sete arquivos `.blend` seguida da auditoria das cinco cenas.

A tentativa no batchmode não chegou ao método de importação/auditoria. O Editor da cópia terminou com **exit code 199**; o log registra falhas de conexão e inicialização do Unity Licensing Client, inclusive `Unable to connect to the Unity Licensing Client; aborting.` e `'com.unity.editor.headless' was not found.` em `Logs/unity6-phase2a-copy-batch.log`. Portanto, esta tentativa não demonstra falha do Blender nem resultado de relink.

No projeto de trabalho, `Library/EditorInstance.json` ainda identifica a instância Unity 6000.6.10f1 PID 10732, e uma abertura exclusiva de `Temp/UnityLockfile` falhou porque outro processo mantém o arquivo aberto. Não removi o lock nem encerrei processos. A automação de UI foi interrompida pelo Escape físico do usuário; não foram enviados outros comandos de UI. Como não houve reimportação verificável, nenhum `.meta` ou cena de relink foi aplicado, e não fiz commit/push desta fase.

### Fase 2B — investigação do pacote instalado

As referências abaixo são do pacote `com.immersive.framework v1.3.0`, instalado em `Library/PackageCache/com.immersive.framework@ed353f909743`.

#### a. Opt-out suportado do bootstrap

Existe uma opção suportada `CurrentSceneOnly`, exposta pelo enum `FrameworkEditorPlayModeStartup` (`Runtime/Authoring/FrameworkEditorPlayModeStartup.cs:6-12`) e pelo setting `EditorPlayModeStartup` (`Runtime/Authoring/ImmersiveFrameworkSettingsAsset.cs:21,33`). O controller aplica essa opção limpando `EditorSceneManager.playModeStartScene` (`Editor/PlayMode/FrameworkEditorPlayModeStartupController.cs:56-64,153-160`); no bootstrap, sob `UNITY_EDITOR`, ela registra “Boot skipped.” e retorna (`Runtime/Bootstrap/ImmersiveFrameworkBootstrap.cs:35-41,425-430`). O comentário do enum especifica que builds Player/runtime continuam usando `FrameworkStartup` (`FrameworkEditorPlayModeStartup.cs:6-12`). Assim, a opção permite testar a cena atual no **Play Mode do Editor**, mas não desativa o bootstrap em builds.

Esse modo também não torna a configuração de authoring válida: o validator ainda informa que falta Active Game Application (`Editor/Validation/FrameworkAuthoringValidator.cs:48-60`). O setting não foi alterado nesta investigação.

#### b. ProgressionSave sem GameApplication/Session/Route

`IProgressionSaveStore` é uma interface pública de backend (`Runtime/ProgressionSave/IProgressionSaveStore.cs:15`). `ProgressionSaveRuntime` recebe apenas um store injetado no construtor e se descreve como lifecycle-neutral; o tipo está marcado Experimental (`Runtime/ProgressionSave/ProgressionSaveRuntime.cs:8-18`). O backend JSON também pode ser criado diretamente com `JsonProgressionSaveStore.CreateDefault(string productName)` (`Runtime/ProgressionSave/JsonProgressionSaveStore.cs:132`). Isso permite uma integração standalone se o jogo construir/injetar esses objetos e possuir explicitamente o ciclo de vida.

`ProgressionSaveProfile` também está marcado Experimental e oferece `TryCreateStore`; seu contexto de criação recebe um nome de aplicação como string (`Runtime/ProgressionSave/Authoring/ProgressionSaveProfile.cs:18-22,92-122`; `Runtime/ProgressionSave/Authoring/ProgressionSaveStoreCreationContext.cs:17-26`). A composição canônica do Framework, porém, resolve o profile a partir de um `GameApplicationAsset` (`Runtime/ProgressionSave/Authoring/ProgressionSaveApplicationComposition.cs:19-20,45-48`); o guia diz que o bootstrap padrão entrega o runtime pelo ciclo de vida da aplicação (`Documentation~/Guides/Progression-Save-Authoring.md:43-50`). Conclusão: há caminho técnico independente de App/Session/Route, mas as superfícies principais de runtime/profile são experimentais; isso não foi promovido nem testado como integração de gameplay.

#### c. Menor bootstrap válido e impacto de uma Route para o menu

O guia Getting Started não exige Activity para toda inicialização: exige Game Application ativa e política de Frame Rate válida; Route com cena principal carregável no Build Profile; Startup Activity apenas se a Route deve abrir uma automaticamente; Persistent Content Scene salva, atribuída e habilitada no Build Profile; e Camera Output válido com Unity Camera, Cinemachine Brain e persistent fallback rig mesmo com Player Session desligada (`Documentation~/Guides/Getting-Started.md:11-16`). Isso corrige a hipótese inicial do task file: **Activity é opcional** para uma Route de menu sem Activity.

Em runtime, o validator exige Active Game Application, configuração de câmera, Startup Route e Primary Scene (`Runtime/Bootstrap/FrameworkBootValidator.cs:37-42,63-88`). `GameApplicationAsset` também contém configuração de Player Session (desabilitada por padrão), Camera Session e Persistent Content (`Runtime/Authoring/GameApplicationAsset.cs:33-41,58-71,93-134`). O fluxo documentado pede que a aplicação solicite a Startup Route durante o boot; a Route controla sua cena principal e Activity inicial opcional (`Documentation~/Guides/Game-Flow.md:9-18,36-39`).

Logo, uma Route mínima apontando para `MenuInicialNovo` cobre a parte Route/cena **se** essa cena estiver no Build Profile ativo e os demais requisitos de Application, Frame Rate, Persistent Content e câmera forem satisfeitos. Não é apenas um Route asset isolado. Ao adotar o bootstrap, o Framework passa a controlar o startup da aplicação, o ciclo da Session/câmeras e a ativação/lifetime do conteúdo persistente e da cena principal da Route. Isso não migra automaticamente os botões de navegação existentes; eventual convivência com o scene management atual requer decisão do dono. Nenhum asset foi criado para provar essa hipótese.

### Encaminhamento

Não reconstruir os prefabs após esta falha. A Fase 2A só poderá ser reaberta quando o Unity conseguir localizar e importar os `.blend`. A Fase 2B está reportada para decisão do dono sobre usar `CurrentSceneOnly` no Editor, integrar ProgressionSave standalone ou adotar o bootstrap com os assets e lifetimes descritos. Não iniciar Play Mode/regressão da Fase 2C antes dessa decisão e de um relink aprovado.

### Resultado final da Fase 2A (cópia descartável)

Esta seção registra a segunda execução, que terminou a auditoria e substitui a descrição preliminar da primeira tentativa acima. O Blender 5.3.1 existe em `D:/Program Files (x86)/Steam/steamapps/common/Blender/blender.exe`; o comando PowerShell o resolve pelo `PATH`. O primeiro batch Unity parou com exit code 199 por falha no Licensing Client. A segunda execução conectou ao Licensing Client, resolveu o UPM e executou `Unity6Phase2AReimport.ReimportAndAudit` na cópia.

Mesmo com o Blender instalado, o log registrou `Blender could not be found.`. Havia 259 ocorrências no log, incluindo as importações forçadas dos sete assets. O Windows não tinha associação padrão para `.blend`; criei temporariamente uma associação HKCU para o Blender Steam e confirmei via API do Windows que ela resolvia para esse `blender.exe`. A auditoria ainda encontrou `mainType=UnityEditor.DefaultAsset` em todos os sete:

| Arquivo | Tipo principal após reimport |
| --- | --- |
| `Assets/3DAssets/Cenarios/Airport/Airport.blend` | `UnityEditor.DefaultAsset` |
| `Assets/3DAssets/Enemies/Helicopters/Helicopter_M2.blend` | `UnityEditor.DefaultAsset` |
| `Assets/3DAssets/Enemies/ShipTransport/ShipTransport.blend` | `UnityEditor.DefaultAsset` |
| `Assets/3DAssets/Enemies/Helicopters/Helicopter.blend` | `UnityEditor.DefaultAsset` |
| `Assets/3DAssets/StoryTelling/General.blend` | `UnityEditor.DefaultAsset` |
| `Assets/3DAssets/Enemies/ShipTransport/Barco_Hibrido.blend` | `UnityEditor.DefaultAsset` |
| `Assets/3DAssets/Bridges/Forest/Forest_Bridge.blend` | `UnityEditor.DefaultAsset` |

As cinco cenas abriram na cópia em Edit Mode. Resultado: `MenuInicialNovo=2`, `BriefingRoom=8`, `MissionHUB=0`, `GamePlayNovo=0` e `EndGameCredits=1` Missing Prefab; `missingScripts=0` em todas. Todas estavam `dirty=False` e não foram salvas. A associação HKCU temporária foi removida após o teste. O resultado é falha medida do relink; a instrução de parar antes de reconstrução foi aplicada.

A resolução UPM da cópia também avisou que Addressables `1.25.0` foi substituído pelo mínimo `2.11.2`, Splines `2.8.4` por `2.9.2` e Settings Manager `1.0.3` por `2.1.1`.

Evidências: `Logs/unity6-phase2a-copy-batch.log` (primeira tentativa), `Logs/unity6-phase2a-copy-batch-elevated.log` (batch completo) e `_phase2a-project-copy/Logs/unity6-phase2a-audit.txt` (auditoria). O projeto original continua bloqueado pelo Editor PID 10732. Nenhum `.meta` dos sete modelos nem cena de relink foi aplicado nele e não houve commit/push, pois a Fase 2A não foi aprovada.

## Atualização — Fase 3 / opção A (22/12/2026)

O dono selecionou a instalação oficial do Blender. Antes de reimportar, verifiquei os caminhos esperados e o registro do Windows: não existe `C:\Program Files\Blender Foundation` nesta máquina, não encontrei outro `blender.exe` nas pastas de programas/pastas locais consultadas e a única entrada de desinstalação com nome Blender continua sendo a versão Steam em `D:\Program Files (x86)\Steam\steamapps\common\Blender`. A associação atual de `.blend` também não está registrada. Portanto, não havia executável do instalador oficial para a opção A.

Não repeti o reimport com a versão Steam, pois a Fase 2 já mediu que o Unity não a descobriu e manteve os sete arquivos como DefaultAsset. Não apliquei alterações ao projeto de trabalho, não configurei `EditorPlayModeStartup=CurrentSceneOnly` e não rodei Play Mode nem regressão. Os locks `Temp/UnityLockfile` do projeto original e da cópia descartável continuam sem abertura exclusiva; não removi locks nem encerrei processos. Nenhum commit/push foi feito.

Para retomar esta opção, o executável do instalador oficial precisa estar visível para o Unity na máquina. Após isso, repetir primeiro o reimport/auditoria na cópia descartável; só com os sete modelos importados como Model e as cinco cenas com zero Missing Prefab e zero missing scripts aplicar a relink no projeto original e seguir para Play Mode.

## Correção do dono — Blender via Steam (23/12/2026)

O dono esclareceu que usa o Blender via Steam, em `D:/Program Files (x86)/Steam/steamapps/common/Blender/blender.exe`. A seção anterior descreve corretamente por que a opção A (instalador oficial lado a lado) não foi executada, mas sua suposição sobre o instalador desejado não se aplica ao ambiente do dono.

Essa instalação Steam já foi usada no reimport/auditoria da Fase 2A, incluindo uma associação temporária do Windows para esse executável. O Unity ainda registrou `Blender could not be found.` e todos os sete arquivos permaneceram `UnityEditor.DefaultAsset`; a auditoria das cinco cenas encontrou 11 Missing Prefab e zero missing scripts. Portanto, o gate de auditoria limpa não passou e não autoriza aplicar relink ao projeto de trabalho nem executar Play Mode/regressão.

A opção B da Fase 3 (converter os sete arquivos para FBX via Blender CLI e religar instâncias na cópia) continua pendente de decisão explícita do dono. Não iniciei a conversão nem alterei cenas ou assets nesta correção.

## Reexecução da Fase 3 — Blender Steam (23/12/2026)

Após o dono informar que o Blender estava aberto/em execução e pedir nova tentativa, repeti `AssetDatabase.ImportAsset` para os sete `.blend` na cópia descartável `_phase2a-project-copy`, com Unity `6000.6.10f1`. A execução batchmode conseguiu conectar ao Unity Licensing Client e concluiu com exit code 0; o log completo é `Logs/unity6-phase3-steam-reimport-rerun-elevated.log`.

O reimport ainda registrou **7 ocorrências** literais de `Blender could not be found.`. A auditoria gerada em `_phase2a-project-copy/Logs/unity6-phase2a-audit.txt` mostra `UnityEditor.DefaultAsset` para os sete arquivos. As cinco cenas abriram sem alterações (`dirty=False`), com `missingScripts=0`; Missing Prefab permaneceu em `MenuInicialNovo=2`, `BriefingRoom=8`, `MissionHUB=0`, `GamePlayNovo=0` e `EndGameCredits=1`.

Como o gate não passou, não apliquei mudanças ao projeto de trabalho, não configurei `EditorPlayModeStartup=CurrentSceneOnly` e não rodei Play Mode nem regressão desktop. Não fiz commit/push. A conversão/relink via FBX da opção B continua dependendo da escolha explícita do dono.

## Atualização final — Fase 3 / associação Windows e Play Mode via CLI (23/12/2026)

Esta atualização substitui o resultado da reexecução anterior acima. O dono associou `.blend` ao Blender Steam no Windows e pediu que eu tentasse novamente. A importação passou, foi aplicada ao projeto de trabalho após a auditoria limpa da cópia, e `CurrentSceneOnly` foi configurado para o Play Mode do Editor. Não criei asset do Framework nem Game Application.

### Relink e auditoria das cenas

Com Unity `6000.6.10f1`, o `.blend` associado ao Blender Steam não gerou mais `Blender could not be found.`. Os sete arquivos foram importados como modelos (`mainType=UnityEngine.GameObject`); o `FBXImporter` emitiu sete avisos `generated inconsistent result`, um por arquivo. A auditoria na cópia e no projeto de trabalho terminou com zero Missing Prefab e zero missing scripts nas cinco cenas; todas ficaram `dirty=False` e não foram salvas pela auditoria.

O projeto de trabalho recebeu o mesmo relink dos sete modelos e a auditoria confirmou o resultado limpo. `EditorPlayModeStartup=CurrentSceneOnly` também foi gravado em `Assets/_Project/Settings/ImmersiveFramework/Resources/ImmersiveFrameworkSettings.asset` (`editorPlayModeStartup: 1`). O log do Framework confirma `Boot skipped. editorPlayModeStartup='CurrentSceneOnly'`, mantendo o teste limitado ao Editor e sem um Game Application.

### Play Mode e regressão desktop

O lote final usou apenas Unity CLI (`-batchmode -force-d3d11`) na cópia descartável, Unity `6000.6.10f1` e AMD Radeon RX 6600. O método do probe compilou e executou. O processo terminou com **exit code 1** porque o probe registrou falhas de regressão; esse código não é um erro de compilação.

| Cena | Entrou em Play Mode | Missing scripts | Erros runtime no sample direto |
| --- | --- | ---: | ---: |
| `MenuInicialNovo` | Sim | 0 | 0 |
| `BriefingRoom` | Sim | 0 | 0 |
| `MissionHUB` | Sim | 0 | 1.587 |
| `GamePlayNovo` | Sim | 0 | 5.016 |
| `EndGameCredits` | Sim | 0 | 0 |

Os erros dos dois samples com contagem alta são repetidos `NullReferenceException: Object reference not set to an instance of an object`. O log também contém `ArgumentNullException: Value cannot be null. Parameter name: source`; o primeiro stack relevante passa por Addressables (`AddressableAssetSettingsLocator.GatherAllAssets`) e pela pré-carga de tabelas do Unity Localization (`PreloadLocaleOperation`). O probe registra os primeiros 20 erros literais por cena e agrega os demais; as contagens não representam 1.587/5.016 call sites diferentes.

A cadeia de navegação do menu passou: `GameStart_Btn` abriu o painel de modos, `MissionMode_Btn` executou o `ButtonPlayAnimation` configurado, a Timeline levou a `MissionHUB`, e `Start_Mission_Btn` chegou a `GamePlayNovo`. `FLOW_PLAY_EXIT runtimeErrors=0`. A inicialização Steam também passou (`componentFound=True`, `connected=True`).

O teste Carter **não passou**: `GameSaveHandler` foi encontrado e `SaveManager.IsInitialized=True`, mas `SaveManager.GetSaveObject<RiverSaveObject>()` retornou `null`; leitura/gravação não pôde ser exercitada. O asset `[Save Manager] Save Data Asset` está com `saveData: []`, e `[Save Manager] Runtime Settings Asset` tem `saveDataAsset: {fileID: 0}`. Não corrigi nem criei configuração de save nesta fase.

**Veredito do gate do Editor: NÃO PASSOU.** As cinco cenas entram em Play Mode e não têm missing scripts; navegação e Steam passaram. A regressão ainda falha pelos erros repetidos de Addressables/Localization em `MissionHUB` e `GamePlayNovo`, e pela ausência do `RiverSaveObject` do Carter. Não houve commit nem push porque o gate do Editor está reprovado e o worktree contém alterações locais/generated de outras etapas. O smoke Android e o gate de build do Framework continuam separados e não foram executados.

### Estimativa e recomendação atualizadas

Estimo **2–5 dias de engenharia restantes para passar o gate do Editor**, principalmente para diagnosticar/corrigir a pré-carga Addressables/Localization e configurar/testar o save Carter, seguidos pela repetição da regressão. A estimativa não inclui uma decisão sobre Game Application ou o gate de build/Android. Manter a branch isolada até esses dois blockers passarem; não integrar nem iniciar smoke Android agora.

Evidências finais:

- Projeto de trabalho: `Logs/unity6-phase3-working-relink-audit.log` e `Logs/unity6-phase2a-audit.txt`.
- Cópia descartável: `_phase2a-project-copy/Logs/unity6-phase3-windows-association-rerun.log` e `_phase2a-project-copy/Logs/unity6-phase2a-audit.txt`.
- Play Mode completo via CLI: `_phase2a-project-copy/Logs/unity6-phase3-cli-playmode-complete.log`.
- Resultado resumido do probe: `_phase2a-project-copy/Logs/unity6-phase3-playmode-probe.txt`.

## Atualização final — Fase 4 / Addressables, Localization e Carter (24/12/2026)

Esta atualização substitui a leitura de Carter e a hipótese sobre os grupos Addressables da Fase 3. A Unity usada foi `6000.6.10f1`; a regressão final foi executada no projeto de trabalho via CLI com `-batchmode -force-d3d11`. Não criei asset do Framework, Game Application, save object ou implementação de `IProgressionSaveStore`.

### Configuração e pacotes

- Removi de `AddressableAssetSettings.asset` quatro referências nulas de grupos e uma referência a um GUID de grupo ausente. A auditoria posterior encontrou `groups=44`, `nullGroups=0`, `missingPath=0`, `nullMainType=0`, `nullMainAsset=0` e 42 entradas de preload válidas.
- O `Localization Settings` continua configurado para preload do locale selecionado (`preloadBehavior=1`) e inicialização assíncrona (`initializeSync=False`). Não desliguei o preload para contornar a exceção.
- `com.unity.localization` permanece em `1.5.14`. A resolução UPM da Unity `6000.6.10f1` mantém `com.unity.addressables` em `2.11.2`, embora Localization declare mínimo `1.25.0`. A Unity lista Addressables `2.11.2` e Localization `1.5.14` como releases para o Editor `6000.6` ([Addressables](https://docs.unity.com/en-us/engine/6000.6/manual/packages-list/packages-all/pack-safe/com-unity-addressables), [Localization](https://docs.unity.com/en-us/engine/6000.6/manual/packages-list/packages-all/pack-safe/com-unity-localization)). A tentativa de fixar Addressables em `1.25.0` foi sobrescrita pela versão mínima exigida pelo Editor; removi o pin temporário. O erro de runtime continuou mesmo com os grupos inválidos removidos.
- O Carter foi religado à configuração já existente: o Runtime Settings agora aponta para o Save Data Asset existente, e o Save Data Asset lista `PlayerSaveSaveObject.asset`. Não criei outro objeto de save.

### Regressão Play Mode via CLI

O probe completo e concluído é `Logs/unity6-phase4-cli-playmode-d3d11-rerun.log`; o resumo estruturado está em `Logs/unity6-phase4-probe.txt`. A tentativa D3D11 anterior que parou durante a transição não foi usada para o veredito. O uso de D3D11 evita confundir os erros do jogo com falhas de `RenderTexture` do modo `-nographics`.

| Cena aberta diretamente | Missing scripts | Erros runtime no sample |
| --- | ---: | ---: |
| `MenuInicialNovo` | 0 | 0 |
| `BriefingRoom` | 0 | 0 |
| `MissionHUB` | 0 | 2.868 |
| `GamePlayNovo` | 0 | 5.982 |
| `EndGameCredits` | 0 | 1 |

Em `MissionHUB` e `GamePlayNovo`, o probe registrou milhares de `NullReferenceException` e um `ArgumentNullException` por sample. O stack da exceção Addressables/Localization passa por `CompilationPipeline.GetAssemblies()` → `AddressableAssetUtility.MapEditorTypeToRuntimeType` → `AddressableAssetSettingsLocator.GatherEntryLocations/Locate` → `PreloadLocaleOperation.BeginPreloading/Execute`. Isso confirma que limpar as referências de grupo corrigiu a configuração serializada, mas não resolveu a falha de runtime.

As primeiras 20 mensagens literais do sample de `MissionHUB` foram 19 ocorrências de `NullReferenceException: Object reference not set to an instance of an object` e uma ocorrência de `ArgumentNullException: Value cannot be null. | Parameter name: source`, na posição 5. Em `GamePlayNovo`, foram as mesmas duas mensagens, com o `ArgumentNullException` na posição 6. O probe registra essas primeiras 20 ocorrências por cena e agrega as restantes; não são milhares de call sites diferentes.

A navegação funcionou: `GameStart_Btn`, `MissionMode_Btn` e `Start_Mission_Btn` chegaram de Menu a `MissionHUB` e `GamePlayNovo`. No sample do fluxo, `missingScripts=0`, `runtimeErrors=0` e `SteamConnectionManager.ConnectedToSteam=True`. O resultado do fluxo não elimina a falha dos samples diretos de `MissionHUB` e `GamePlayNovo`.

### Carter

No primeiro processo, o Carter gravou `wallet=7654321` em `EditorSave/save.sf` e confirmou que o arquivo existia. No processo Unity seguinte, `SaveManager.IsInitialized=True` e `GetSaveObject<RiverSaveObject>()` encontrou o objeto existente, mas o valor lido foi `wallet=1`, não o sentinel `7654321`; `fileExists=True`, resultado **FAIL**. Portanto, a escrita e a descoberta do objeto funcionam, mas a leitura persistente após relaunch ainda não passou.

O probe usou identidade isolada (`Unity6Phase4Probe/RiverAttackCarterRoundTripProbe`), restaurou `companyName=Immersive Games`, `productName=New River Attack` e a preferência original de auto update do Carter (`True`), e removeu o arquivo de save temporário. O asset existente permaneceu com seu valor serializado original `wallet=1`.

### Veredito e recomendação

**Veredito do gate do Editor: NÃO PASSOU.** Compilação e abertura das cinco cenas ocorreram, sem missing scripts. Ainda falham a regressão direta de Addressables/Localization em `MissionHUB` e `GamePlayNovo`, um `NullReferenceException` em `EndGameCredits` e a leitura do save Carter depois de reiniciar o Editor. Navegação e inicialização Steam passaram no sample.

Não fiz commit nem push porque o gate não passou. A estimativa de `2–5 dias` de engenharia para passar o gate do Editor permanece, com incerteza alta: falta localizar a origem de `CompilationPipeline.GetAssemblies()`/Addressables e entender por que o Carter não reaplica o arquivo persistido. Não inclui regressão Android nem o gate de build do Framework.

Evidências desta fase:

- Auditoria de Addressables/Localization: `Logs/unity6-phase4-addressables-postfix-audit.log`.
- Probe completo: `Logs/unity6-phase4-cli-playmode-d3d11-rerun.log` e `Logs/unity6-phase4-probe.txt`.
- Carter após relaunch e restauração: `Logs/unity6-phase4-carter-relaunch.log`.

## Fechamento — Fase 5 / amostras equivalentes, Carter e gate do Editor (24/12/2026)

A validação foi feita com Unity `6000.6.10f1`, exclusivamente pela CLI e em `-force-d3d11`. Nenhum asset do Framework foi criado; não desliguei o preload de Localization nem alterei o gameplay para fazer o probe passar.

### Contradição entre abertura direta e navegação

Os números da Fase 4 não eram comparáveis: cenas abertas diretamente e a navegação tinham janelas e momentos de leitura diferentes. O zero do fluxo, sozinho, não provava que o contador havia observado o mesmo intervalo que os samples diretos.

Na Fase 5, cada sample reseta o mesmo contador e observa quatro segundos. Os samples diretos começam ao abrir cada cena; os samples de MissionHUB e GamePlayNovo começam depois da navegação real pelo menu. O resultado controlado foi:

| Sample | Erros runtime | Missing scripts | Contexto |
| --- | ---: | ---: | --- |
| MenuInicialNovo direto | 0 | 0 | Cena aberta sem navegação anterior |
| BriefingRoom direto | 0 | 0 | Cena aberta diretamente |
| MissionHUB direto | 2.691 | 0 | Estado do jogo ainda não inicializado pelo menu |
| GamePlayNovo direto | 5.602 | 0 | Estado do jogo ainda não inicializado pelo menu |
| EndGameCredits direto | 0 | 0 | Sample de quatro segundos |
| MissionHUB pelo menu | 0 | 0 | Contador resetado; janela de 4,001 s |
| GamePlayNovo pelo menu | 0 | 0 | Contador resetado; janela de 4,001 s; Steam conectado |

Os erros repetidos nos dois samples diretos têm o stack `NewRiverAttack.GameManagers.GameManager.Update()` em `Assets/NewRiverAttack/GameManagers/GameManager.cs:54`; o primeiro foi no frame 2, marcado pelo probe como primeiro frame da amostra. Essa linha consulta `StateManager.GetCurrentState.StateInitialized`. Abrir MissionHUB ou GamePlayNovo sem passar pelo menu deixa esse estado ausente. A navegação real inicializa o estado antes de chegar às cenas e não reproduziu os erros.

Houve também um `ArgumentNullException` antes do callback `EnteredPlayMode`, durante a ativação direta da cena. O stack completo foi:

```text
ArgumentNullException: Value cannot be null.
Parameter name: source
System.Linq.Enumerable.Where[TSource](IEnumerable<TSource> source, ...)
ImmersiveGames.AudioManager.GetAudioEventForState(...) — AudioManager.cs:56
ImmersiveGames.AudioManager.PlayBGM(String state) — AudioManager.cs:93
ImmersiveGames.AudioManager.PlayBGM(IState state) — AudioManager.cs:88
ImmersiveGames.StateManagers.StateManager.ChangeStateAsync(String stateName) — StateManager.cs:46
NewRiverAttack.GameManagers.GameManager.OnEnable() — GameManager.cs:49
UnitySynchronizationContext.ExecuteTasks()
```

Esse erro de inicialização também é exclusivo da abertura direta do probe e ocorre antes da janela de quatro segundos. Ele aponta para a lista de eventos de áudio nula no caminho de inicialização isolado; não é um erro do contador de Localization.

O agregado `FLOW_RESULT failed=True` no arquivo do probe é uma flag persistente que já havia sido marcada pelos samples diretos; os resultados individuais do menu, MissionHUB e GamePlayNovo no fluxo são zero. O veredito abaixo considera esses samples do fluxo e as demais verificações, sem interpretar a flag agregada como erro dentro da navegação.

No fluxo real, o sample do menu registrou `LocalizationSettings.InitializationOperation.IsDone=True`, `Status=Succeeded`, locale `pt-BR`; MissionHUB e GamePlayNovo ficaram em zero. Addressables `2.11.2` e Localization `1.5.14` permanecem instalados, preload continua ativo e nenhuma alteração adicional de pacote foi necessária para o fluxo medido. O stack antigo que atravessa `CompilationPipeline.GetAssemblies`, `AddressableAssetUtility.MapEditorTypeToRuntimeType` e `PreloadLocaleOperation` continua registrado nos logs da Fase 4 como ocorrência do caminho de preload em abertura fria; ele não apareceu nos samples do fluxo inicializado e não deve ser confundido com o `ArgumentNullException` de `AudioManager` acima.

### EndGameCredits

O único erro da Fase 4 foi registrado como a mensagem literal `NullReferenceException: Object reference not set to an instance of an object`, sem stack no probe daquela fase. O log completo também não contém frames atribuíveis com segurança a esse NRE; por isso não atribuo a ele o stack separado de preload Addressables/Localization. A Fase 5 não reproduziu o erro: o sample do probe completo marcou zero e uma execução fria isolada de 4,001 s também terminou com `runtimeErrors=0 missingScripts=0`. Como o erro não reapareceu e o probe antigo não capturou a pilha, o stack histórico não pode ser recuperado sem inventar frames.

### Carter: round-trip após saída real do processo

A primeira tentativa da Fase 5 gravou o sentinel e depois parou o Play Mode antes de sair do Editor. Esse retorno ao Edit Mode restaurou o valor serializado `wallet=1` e o AutoSave do Carter gravou esse valor; o arquivo passou de 4.796 bytes/hash `674cd889d7f83f2cb92d6c567750f9e11f7d0b6e3b4f135acabc122db498f880` para 4.790 bytes/hash `159afef60e65f52f65943d71f5481dd3ffa6804605a56e177c4de2b000da72ce`. Isso explica o FAIL anterior sem atribuí-lo à leitura do arquivo no novo processo.

Repeti o teste com a identidade isolada `Unity6Phase5Probe / RiverAttackCarterRoundTripProbe` e saí do processo ainda em Play Mode. O caminho absoluto foi `C:\Users\renat\AppData\LocalLow\Unity6Phase5Probe\RiverAttackCarterRoundTripProbe\EditorSave\save.sf`. `GameSaveHandler.SaveGameData()` escreveu `wallet=7654321`; após o processo terminar, o save continuava com 4.796 bytes, continha o sentinel e preservava o hash `674cd889d7f83f2cb92d6c567750f9e11f7d0b6e3b4f135acabc122db498f880`.

Em um processo Unity novo, `SaveManager.IsInitialized=True`, `RiverSaveObject` foi encontrado, e a leitura retornou `wallet=7654321`; o `gameOptionsWallet` também era `7654321`. Resultado `CARTER_RELAUNCH ... result=PASS`. A inicialização Carter chama `LoadFromFile()` e `SaveObject.Load()` antes do splash (`SaveManager.cs:133-163`); `GameSaveHandler.OnEnable()` chama `LoadGameData()`, que chama `saveObject.Load()` (`GameSaveHandler.cs:33-36,96-100`). Portanto, a configuração existente reaplica o arquivo após relaunch.

`AutoSave=True` e encryption `0:Disabled` durante a validação. A preferência original de auto-update do Carter foi registrada como `True`. O probe a definiu como `False` antes do Play; ao entrar em Play, Carter voltou a reportar `True`, e a nova instância também registrou `True` antes da validação. O valor original `True` foi restaurado ao final. `companyName=Immersive Games` e `productName=New River Attack` também foram restaurados. O arquivo de save isolado foi removido depois da verificação.

### Veredito

**Gate do Editor: PASSOU para o fluxo normal do jogo.** As cinco cenas não têm missing scripts; o fluxo Menu → MissionHUB → GamePlayNovo teve zero erros, Steam conectado e Localization inicializada; Carter persistiu e reaplicou o sentinel em um processo novo. As milhares de exceções vistas ao abrir MissionHUB/GamePlayNovo diretamente são do contexto sem a inicialização da navegação e não ocorrem no caminho medido do jogo.

A instrução da Fase 5 mandava parar e reportar; a entrega inicial respeitou essa regra. Após o dono pedir para avançar, a configuração medida foi registrada em commit separado `4a3181e3` na branch `upgrade/unity-6000.6`, sem tocar `main` ou `mobile/port-base`. Não executei gate de build do Framework nem regressão Android.

Evidências:

- Comparação completa, stacks e navegação: `Logs/unity6-phase5-probe.txt` e `Logs/unity6-phase5-final-probe.log`.
- Carter escrevendo e saindo em Play Mode: `Logs/unity6-phase5-carter-live-exit-d3d11.log`; save após saída: `Logs/unity6-phase5-carter-after-live-exit.json` e `.txt`.
- Carter após relaunch: `Logs/unity6-phase5-carter-live-write-relaunch.log` e `Logs/unity6-phase5-carter-relaunch-after-load.json`.
- Repetição fria de EndGameCredits: `Logs/unity6-phase5-endgame-cold-direct.log`.
- Erro histórico sem stack de EndGameCredits e stack Addressables/Localization: `Logs/unity6-phase4-probe.txt` e `Logs/unity6-phase4-cli-playmode-d3d11-rerun.log`.
