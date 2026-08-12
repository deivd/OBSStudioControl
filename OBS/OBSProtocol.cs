using OBSStudioControl.OBS.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Security.Cryptography;
using System.Text;
using OBSStudioControl.OBS.Requests;
using OBSStudioControl.OBS.Responses;
using OBSStudioControl.OBS.Events;


namespace OBSStudioControl.OBS
{
    public class OBSProtocol
    {

        public event EventHandler<string> LogReceived;
        public event EventHandler<string> SendMessage;
        public event EventHandler<SceneListResponse> SceneListReceived;
        public event EventHandler<string> CurrentProgramSceneChanged;
        public event EventHandler<StreamStatusResponse> StreamStatusReceived;
        public event EventHandler<string> StreamStateChanged;
        public event EventHandler<StatsResponse> StatsReceived;
        public event EventHandler<RecordingStatusResponse> RecordingStatusReceived;
        public event EventHandler<RecordingStateChangedEvent> RecordingStateChanged;



        public string Password { get; set; }

        public bool Identified { get; private set; }


        private void Log(string message)
        {
            LogReceived?.Invoke(
                this,
                message
            );
        }


        private void Send(string json)
        {
            Log("OBS SEND:");
            Log(json);

            SendMessage?.Invoke(
                this,
                json
            );
        }



        public void ProcessMessage(string json)
        {

            try
            {
                OBSMessage message =
                    JsonConvert.DeserializeObject<OBSMessage>(
                        json
                    );


                switch (message.op)
                {

                    case 0:
                        HandleHello(json);
                        break;


                    case 2:
                        HandleIdentified(json);
                        break;


                    case 5:
                        HandleEvent(json);
                        break;


                    case 7:
                        HandleRequestResponse(json);
                        break;


                    default:
                        Log(
                            "OBS OP não tratado: "
                            + message.op
                        );
                        break;
                }

            }
            catch (Exception ex)
            {
                Log(
                    "Erro processando OBS: "
                    + ex.Message
                );
            }

        }



        private void HandleHello(string json)
        {
            Log("OBS Hello recebido");

            try
            {
                var root = Newtonsoft.Json.Linq.JObject.Parse(json);

                var authentication =
                    root["d"]?["authentication"];

                if (authentication != null)
                {
                    string salt =
                        authentication["salt"]?.ToString();

                    string challenge =
                        authentication["challenge"]?.ToString();

                    Log("OBS authentication detectada");

                    string authResponse =
                        ComputeAuthentication(
                            Password,
                            salt,
                            challenge
                        );

                    Log("Autenticação calculada");

                    SendIdentify(authResponse);
                }
                else
                {
                    Log("OBS não solicitou autenticação");

                    SendIdentify();
                }
            }
            catch (Exception ex)
            {
                Log(
                    "Erro processando Hello: "
                    + ex.Message
                );
            }
        }




        private void HandleIdentified(string json)
        {
            Identified = true;

            Log("OBS Identified recebido");
            Log("OBS pronto para receber comandos");

            Log(json);

            GetSceneList();
            GetStreamStatus();
            GetRecordStatus();
        }


        private void SendIdentify(string authentication = null)
        {
            string identify;


            if (string.IsNullOrEmpty(authentication))
            {
                identify =
                    @"{
                ""op"":1,
                ""d"":{
                    ""rpcVersion"":1
                }
            }";
            }
            else
            {
                identify =
                    $@"{{
                        ""op"":1,
                        ""d"":{{
                            ""rpcVersion"":1,
                            ""authentication"":""{authentication}""
                        }}
                    }}";
            }


            Send(identify);
        }



        private string ComputeAuthentication(
            string password,
            string salt,
            string challenge)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // 1) secret = Base64(SHA256(password + salt))
                byte[] secretBytes = sha256.ComputeHash(
                    Encoding.UTF8.GetBytes(password + salt)
                );

                string secret =
                    Convert.ToBase64String(secretBytes);


                // 2) authentication = Base64(SHA256(secret + challenge))
                byte[] authBytes = sha256.ComputeHash(
                    Encoding.UTF8.GetBytes(secret + challenge)
                );

                return Convert.ToBase64String(authBytes);
            }
        }


        private void GetSceneList()
        {
            Send(
                SceneRequests.GetSceneList()
            );
        }




        private void HandleRequestResponse(string json)
        {
            Log("OBS RequestResponse recebido");

            try
            {
                var root =
                    Newtonsoft.Json.Linq.JObject.Parse(json);

                string requestType =
                    root["d"]?["requestType"]?.ToString();

                bool result =
                    root["d"]?["requestStatus"]?["result"]?.Value<bool>()
                    ?? false;

                int code =
                    root["d"]?["requestStatus"]?["code"]?.Value<int>()
                    ?? 0;

                string comment =
                    root["d"]?["requestStatus"]?["comment"]?.ToString();


                Log("Request: " + requestType);

                if (result)
                {
                    Log(
                        "Request concluído com sucesso: "
                        + requestType
                    );
                }
                else
                {
                    Log(
                        "Erro na request: "
                        + requestType
                    );

                    Log(
                        "Code: "
                        + code
                    );

                    if (!string.IsNullOrEmpty(comment))
                    {
                        Log(
                            "Comment: "
                            + comment
                        );
                    }
                }

                if (result)
                {
                    switch (requestType)
                    {
                        case "StartRecord":
                            Log("Comando de gravação aceito: StartRecord");
                            break;

                        case "StopRecord":
                            Log("Comando de gravação aceito: StopRecord");
                            break;

                        case "PauseRecord":
                            Log("Comando de gravação aceito: PauseRecord");
                            break;

                        case "ResumeRecord":
                            Log("Comando de gravação aceito: ResumeRecord");
                            break;
                    }
                }


                if (requestType == "GetSceneList" && result)
                {
                    var responseData =
                        root["d"]?["responseData"];

                    SceneListResponse sceneList =
                        OBSResponseRouter.HandleSceneList(
                            responseData
                        );

                    SceneResponseHandler.LogSceneList(
                        sceneList,
                        Log
                    );

                    if (sceneList != null)
                    {
                        SceneListReceived?.Invoke(
                            this,
                            sceneList
                        );
                    }
                }


                if (requestType == "GetStreamStatus" && result)
                {
                    var responseData =
                        root["d"]?["responseData"];

                    StreamStatusResponse streamStatus =
                        StreamResponseHandler.ParseStreamStatus(
                            responseData
                        );

                    if (streamStatus != null)
                    {
                        Log(
                            "Streaming ativo: "
                            + streamStatus.outputActive
                        );

                        Log(
                            "Reconectando: "
                            + streamStatus.outputReconnecting
                        );

                        Log(
                            "Tempo de transmissão: "
                            + streamStatus.outputTimecode
                        );

                        Log(
                            "Bytes enviados: "
                            + streamStatus.outputBytes
                        );

                        Log(
                            "Frames perdidos: "
                            + streamStatus.outputSkippedFrames
                        );

                        StreamStatusReceived?.Invoke(
                            this,
                            streamStatus
                        );
                    }
                }


                if (requestType == "GetStats" && result)
                {
                    var responseData =
                        root["d"]?["responseData"];

                    StatsResponse stats =
                        StatsResponseHandler.ParseStats(
                            responseData
                        );

                    if (stats != null)
                    {
                        Log("OBS Stats:");

                        Log(
                            "CPU: "
                            + stats.cpuUsage
                            + " %"
                        );

                        Log(
                            "Memory: "
                            + stats.memoryUsage
                            + " MB"
                        );

                        Log(
                            "FPS: "
                            + stats.activeFps
                        );

                        Log(
                            "Render Time: "
                            + stats.averageFrameRenderTime
                            + " ms"
                        );

                        Log(
                            "Render Skipped Frames: "
                            + stats.renderSkippedFrames
                        );

                        Log(
                            "Output Skipped Frames: "
                            + stats.outputSkippedFrames
                        );

                        StatsReceived?.Invoke(
                            this,
                            stats
                        );
                    }
                }

                if (requestType == "GetRecordStatus" && result)
                {
                    var responseData =
                        root["d"]?["responseData"];

                    RecordingStatusResponse recordingStatus =
                        RecordingResponseHandler.ParseRecordingStatus(
                            responseData
                        );

                    if (recordingStatus != null)
                    {
                        Log(
                            "Recording ativo: "
                            + recordingStatus.outputActive
                        );

                        Log(
                            "Recording pausado: "
                            + recordingStatus.outputPaused
                        );

                        Log(
                            "Tempo de gravação: "
                            + recordingStatus.outputTimecode
                        );

                        Log(
                            "Bytes gravados: "
                            + recordingStatus.outputBytes
                        );

                        RecordingStatusReceived?.Invoke(
                            this,
                            recordingStatus
                        );
                    }
                }


            }
            catch (Exception ex)
            {
                Log(
                    "Erro processando RequestResponse: "
                    + ex.Message
                );
            }
        }




        public void SetCurrentProgramScene(string sceneName)
        {
            if (!Identified)
            {
                Log("OBS não está pronto para receber comandos");
                return;
            }

            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Log("Nome da cena inválido");
                return;
            }

            Send(
                SceneRequests.SetCurrentProgramScene(
                    sceneName
                )
            );
        }


        private void HandleEvent(string json)
        {
            try
            {
                var root =
                    Newtonsoft.Json.Linq.JObject.Parse(json);

                string eventType =
                    root["d"]?["eventType"]?.ToString();

                var eventData =
                    root["d"]?["eventData"];

                Log("OBS Event recebido: " + eventType);


                switch (eventType)
                {
                    case "StreamStateChanged":
                        {
                            StreamStateChangedEvent streamEvent =
                                StreamEventHandler.ParseStreamStateChanged(
                                    eventData
                                );

                            if (streamEvent == null)
                                break;

                            Log(
                                "Estado do streaming alterado: "
                                + streamEvent.outputState
                            );

                            Log(
                                "Streaming ativo (evento): "
                                + streamEvent.outputActive
                            );

                            if (!string.IsNullOrEmpty(
                                streamEvent.outputState))
                            {
                                StreamStateChanged?.Invoke(
                                    this,
                                    streamEvent.outputState
                                );
                            }

                            if (streamEvent.outputState == StreamStates.Started ||
                                streamEvent.outputState == StreamStates.Reconnected)
                            {
                                GetStreamStatus();
                            }

                            break;
                        }


                    case "CurrentProgramSceneChanged":
                        {
                            CurrentProgramSceneChangedEvent sceneEvent =
                                SceneEventHandler.ParseCurrentProgramSceneChanged(
                                    eventData
                                );

                            if (sceneEvent == null)
                                break;

                            Log(
                                "Cena atual alterada para: "
                                + sceneEvent.sceneName
                            );

                            if (!string.IsNullOrEmpty(
                                sceneEvent.sceneName))
                            {
                                CurrentProgramSceneChanged?.Invoke(
                                    this,
                                    sceneEvent.sceneName
                                );
                            }

                            break;
                        }


                    case "RecordStateChanged":
                        {
                            RecordingStateChangedEvent recordingEvent =
                                RecordingEventHandler.ParseRecordingStateChanged(
                                    eventData
                                );

                            if (recordingEvent == null)
                                break;

                            Log(
                                "Estado da gravação alterado: "
                                + recordingEvent.outputState
                            );

                            Log(
                                "Recording ativo (evento): "
                                + recordingEvent.outputActive
                            );

                            if (!string.IsNullOrEmpty(
                                recordingEvent.outputPath))
                            {
                                Log(
                                    "Arquivo da gravação: "
                                    + recordingEvent.outputPath
                                );
                            }

                            RecordingStateChanged?.Invoke(
                                this,
                                recordingEvent
                            );

                            break;
                        }


                    case "SceneCreated":
                    case "SceneRemoved":
                    case "SceneNameChanged":
                        {
                            Log(
                                "Lista de cenas alterada no OBS: "
                                + eventType
                            );

                            GetSceneList();

                            break;
                        }


                    default:
                        {
                            Log(
                                "OBS Event ainda não tratado especificamente: "
                                + eventType
                            );

                            break;
                        }
                }


                Log(json);
            }
            catch (Exception ex)
            {
                Log(
                    "Erro processando OBS Event: "
                    + ex.Message
                );
            }
        }



        public void GetStreamStatus()
        {
            if (!Identified)
            {
                Log("OBS não está pronto para receber comandos");
                return;
            }

            Send(
                StreamRequests.GetStreamStatus()
            );
        }


        public void StartStream()
        {
            if (!Identified)
            {
                Log("OBS não está pronto para receber comandos");
                return;
            }

            Send(
                StreamRequests.StartStream()
            );
        }


        public void StopStream()
        {
            if (!Identified)
            {
                Log("OBS não está pronto para receber comandos");
                return;
            }

            Send(
                StreamRequests.StopStream()
            );
        }


        public void GetStats()
        {
            if (!Identified)
            {
                Log("OBS não está pronto para receber comandos");
                return;
            }

            Send(
                StatsRequests.GetStats()
            );
        }


        public void GetRecordStatus()
        {
            if (!Identified)
            {
                Log("OBS não está pronto para receber comandos");
                return;
            }

            Send(
                RecordingRequests.GetRecordStatus()
            );
        }

        public void StartRecord()
        {
            if (!Identified)
            {
                Log("OBS não está pronto para receber comandos");
                return;
            }

            Send(
                RecordingRequests.StartRecord()
            );
        }


        public void StopRecord()
        {
            if (!Identified)
            {
                Log("OBS não está pronto para receber comandos");
                return;
            }

            Send(
                RecordingRequests.StopRecord()
            );
        }


        public void PauseRecord()
        {
            if (!Identified)
            {
                Log("OBS não está pronto para receber comandos");
                return;
            }

            Send(
                RecordingRequests.PauseRecord()
            );
        }


        public void ResumeRecord()
        {
            if (!Identified)
            {
                Log("OBS não está pronto para receber comandos");
                return;
            }

            Send(
                RecordingRequests.ResumeRecord()
            );
        }






    }
}