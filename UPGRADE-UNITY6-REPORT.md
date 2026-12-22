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
