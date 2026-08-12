using System;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using System.Text;
using OBSStudioControl.OBS.Models;
using OBSStudioControl.OBS;
using OBSStudioControl.OBS.Responses;
using OBSStudioControl.OBS.Events;
using OBSStudioControl.OBS.Monitoring;

namespace OBSStudioControl.OBS
{
    public class OBSClient
    {
        private ClientWebSocket socket;
        private CancellationTokenSource cancellation;
        private OBSProtocol protocol;
        private Timer streamStatusTimer;
        private bool streamStatusPolling;
        private readonly StatsMonitor statsMonitor =
            new StatsMonitor();
        private Timer recordingStatusTimer;
        private bool recordingStatusPolling;



        public bool Connected { get; private set; }

        public string Host { get; private set; }

        public int Port { get; private set; }

        public string Password { get; private set; }


        public event EventHandler ConnectionChanged;
        public event EventHandler<string> LogReceived;
        public event EventHandler<SceneListResponse> SceneListReceived;
        public event EventHandler<string> CurrentProgramSceneChanged;
        public event EventHandler<StreamStatusResponse> StreamStatusReceived;
        public event EventHandler<string> StreamStateChanged;
        public event EventHandler<StatsResponse> StatsReceived;
        public event EventHandler<RecordingStatusResponse> RecordingStatusReceived;
        public event EventHandler<RecordingStateChangedEvent> RecordingStateChanged;


        public OBSClient()
        {
            statsMonitor.PollRequested += (s, e) =>
            {
                GetStats();
            };
        }

        public async void Connect(string host, int port, string password)
        {
            Host = host;
            Port = port;
            Password = password;


            socket = new ClientWebSocket();

            cancellation = new CancellationTokenSource();


            // Inicializa o protocolo OBS
            protocol = new OBSProtocol
            {
                Password = Password
            };



            protocol.LogReceived += (s, msg) =>
            {
                Log(msg);
            };

            protocol.SendMessage += async (s, json) =>
            {
                await SendAsync(json);
            };

            protocol.SceneListReceived += (s, sceneList) =>
            {
                SceneListReceived?.Invoke(
                    this,
                    sceneList
                );
            };

            protocol.CurrentProgramSceneChanged += (s, sceneName) =>
            {
                CurrentProgramSceneChanged?.Invoke(
                    this,
                    sceneName
                );
            };

            protocol.StreamStatusReceived += (s, streamStatus) =>
            {
                StreamStatusReceived?.Invoke(
                    this,
                    streamStatus
                );

                if (streamStatus.outputActive)
                {
                    StartStreamStatusPolling();
                }
                else
                {
                    StopStreamStatusPolling();
                }
            };

            protocol.StreamStateChanged += (s, outputState) =>
            {
                StreamStateChanged?.Invoke(
                    this,
                    outputState
                );

                if (outputState == Events.StreamStates.Started ||
                    outputState == Events.StreamStates.Reconnected)
                {
                    StartStreamStatusPolling();
                }
                else if (outputState == Events.StreamStates.Stopping ||
                         outputState == Events.StreamStates.Stopped)
                {
                    StopStreamStatusPolling();
                }
            };

            protocol.StatsReceived += (s, stats) =>
            {
                StatsReceived?.Invoke(
                    this,
                    stats
                );
            };

            protocol.RecordingStatusReceived += (s, recordingStatus) =>
            {
                RecordingStatusReceived?.Invoke(
                    this,
                    recordingStatus
                );

                if (recordingStatus.outputActive)
                {
                    StartRecordingStatusPolling();
                }
                else
                {
                    StopRecordingStatusPolling();
                }
            };

            protocol.RecordingStateChanged += (s, recordingEvent) =>
            {
                RecordingStateChanged?.Invoke(
                    this,
                    recordingEvent
                );

                if (recordingEvent.outputState == Events.RecordingStates.Started ||
                    recordingEvent.outputState == Events.RecordingStates.Resumed)
                {
                    StartRecordingStatusPolling();
                }
                else if (recordingEvent.outputState == Events.RecordingStates.Paused ||
                         recordingEvent.outputState == Events.RecordingStates.Stopping ||
                         recordingEvent.outputState == Events.RecordingStates.Stopped)
                {
                    StopRecordingStatusPolling();
                }
            };

            try
            {
                Uri uri = new Uri(
                    $"ws://{Host}:{Port}"
                );


                await socket.ConnectAsync(
                    uri,
                    cancellation.Token
                );


                Connected = true;


                _ = ReceiveLoop();


                ConnectionChanged?.Invoke(
                    this,
                    EventArgs.Empty
                );


                Log("OBS WebSocket conectado!");
            }
            catch (Exception ex)
            {
                Connected = false;


                Log("Erro OBS: " + ex.Message);


                ConnectionChanged?.Invoke(
                    this,
                    EventArgs.Empty
                );
            }
        }


        public async void Disconnect()
        {
            statsMonitor.Disable();

            StopStreamStatusPolling();

            StopRecordingStatusPolling();

            if (socket != null &&
               socket.State == WebSocketState.Open)
            {
                await socket.CloseAsync(
                    WebSocketCloseStatus.NormalClosure,
                    "Closing",
                    CancellationToken.None
                );
            }


            socket?.Dispose();


            Connected = false;


            ConnectionChanged?.Invoke(
                this,
                EventArgs.Empty
            );
        }



        private async Task ReceiveLoop()
        {
            byte[] buffer = new byte[8192];

            try
            {
                while (socket != null &&
                       socket.State == WebSocketState.Open)
                {
                    WebSocketReceiveResult result =
                        await socket.ReceiveAsync(
                            new ArraySegment<byte>(buffer),
                            CancellationToken.None
                        );

                    // O OBS iniciou/confirmou o fechamento do WebSocket.
                    // Não devemos tentar interpretar isso como JSON.
                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        Log("OBS WebSocket desconectado.");
                        break;
                    }

                    // Ignora mensagens vazias.
                    if (result.Count == 0)
                        continue;

                    string message =
                        Encoding.UTF8.GetString(
                            buffer,
                            0,
                            result.Count
                        );

                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        protocol?.ProcessMessage(message);
                    }
                }
            }
            catch (Exception ex)
            {
                // Se estamos desconectando intencionalmente,
                // não tratamos isso como erro.
                if (Connected)
                {
                    Log(
                        "Erro no ReceiveLoop: "
                        + ex.Message
                    );
                }
            }
        }




        private void Log(string message)
        {
            System.Diagnostics.Debug.WriteLine(message);

            LogReceived?.Invoke(
                this,
                message
            );
        }

        private string ComputeAuthentication(
            string password,
            string salt,
            string challenge)
        {
            return "";
        }

        private async Task SendIdentify(string authentication = null)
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


            byte[] bytes = Encoding.UTF8.GetBytes(identify);


            await socket.SendAsync(
                new ArraySegment<byte>(bytes),
                WebSocketMessageType.Text,
                true,
                CancellationToken.None
            );


            Log("OBS Identify enviado");
        }

        private async Task HandleHello(OBSMessage message)
        {
            if (string.IsNullOrEmpty(Password))
            {
                await SendIdentify();
            }
            else
            {
                Log("OBS solicitou autenticação");

                // próxima etapa:
                // extrair salt e challenge
            }
        }


        private async Task SendAsync(string json)
        {
            if (socket == null)
                return;

            if (socket.State != WebSocketState.Open)
                return;


            byte[] bytes =
                Encoding.UTF8.GetBytes(json);


            await socket.SendAsync(
                new ArraySegment<byte>(bytes),
                WebSocketMessageType.Text,
                true,
                CancellationToken.None
            );
        }


        public void SetCurrentProgramScene(string sceneName)
        {
            if (protocol == null)
            {
                Log("OBS Protocol não inicializado");
                return;
            }

            protocol.SetCurrentProgramScene(sceneName);
        }



        public void GetStreamStatus()
        {
            if (protocol == null)
            {
                Log("OBS Protocol não inicializado");
                return;
            }

            protocol.GetStreamStatus();
        }


        public void StartStream()
        {
            if (protocol == null)
            {
                Log("OBS Protocol não inicializado");
                return;
            }

            protocol.StartStream();
        }


        public void StopStream()
        {
            if (protocol == null)
            {
                Log("OBS Protocol não inicializado");
                return;
            }

            protocol.StopStream();
        }


        private void StartStreamStatusPolling()
        {
            if (streamStatusPolling)
                return;

            streamStatusPolling = true;

            streamStatusTimer = new Timer(
                _ =>
                {
                    GetStreamStatus();
                },
                null,
                TimeSpan.FromSeconds(1),
                TimeSpan.FromSeconds(1)
            );
        }


        private void StopStreamStatusPolling()
        {
            if (!streamStatusPolling)
                return;

            streamStatusPolling = false;

            streamStatusTimer?.Dispose();
            streamStatusTimer = null;
        }


        public void GetStats()
        {
            if (protocol == null)
            {
                Log("OBS Protocol não inicializado");
                return;
            }

            protocol.GetStats();
        }


        public void EnableStatsMonitoring(int intervalMilliseconds)
        {
            statsMonitor.Enable(intervalMilliseconds);
        }

        public void DisableStatsMonitoring()
        {
            statsMonitor.Disable();
        }


        public void GetRecordStatus()
        {
            if (protocol == null)
            {
                Log("OBS Protocol não inicializado");
                return;
            }

            protocol.GetRecordStatus();
        }


        private void StartRecordingStatusPolling()
        {
            if (recordingStatusPolling)
                return;

            recordingStatusPolling = true;

            recordingStatusTimer = new Timer(
                _ =>
                {
                    GetRecordStatus();
                },
                null,
                TimeSpan.FromSeconds(1),
                TimeSpan.FromSeconds(1)
            );
        }


        private void StopRecordingStatusPolling()
        {
            if (!recordingStatusPolling)
                return;

            recordingStatusPolling = false;

            recordingStatusTimer?.Dispose();
            recordingStatusTimer = null;
        }



        public void StartRecord()
        {
            if (protocol == null)
            {
                Log("OBS Protocol não inicializado");
                return;
            }

            protocol.StartRecord();
        }


        public void StopRecord()
        {
            if (protocol == null)
            {
                Log("OBS Protocol não inicializado");
                return;
            }

            protocol.StopRecord();
        }


        public void PauseRecord()
        {
            if (protocol == null)
            {
                Log("OBS Protocol não inicializado");
                return;
            }

            protocol.PauseRecord();
        }


        public void ResumeRecord()
        {
            if (protocol == null)
            {
                Log("OBS Protocol não inicializado");
                return;
            }

            protocol.ResumeRecord();
        }






    }
}