//using System.Threading;
//using prototype_services.Interfaces;
//using Entitas;
//
//namespace prototype_ecs.Systems
//{
//    public sealed class NetworkingSystem : /*JobSystem<NetworkEntity>,*/ IInitializeSystem, IExecuteSystem, ITearDownSystem
//    {
//        private readonly Contexts m_Contexts;
//        private readonly CoreContext _coreContext;
//        
//        private ILogService _logService;
//        private INetworkService m_NetworkService;
//
//        public NetworkingSystem(Contexts contexts/*, int threads*/)
//        {
//            m_Contexts = contexts;
//            _coreContext = contexts.core;
//        }
//
//        public void Initialize()
//        {
//            _logService = _coreContext.logService.Instance;
//            m_NetworkService = _coreContext.networkService.Instance;
//            
//            if (m_NetworkService.Start(m_Contexts, null))
//            {
//                const string hostAddress = "192.168.0.13";
//                const int hostPort = 15000;
//                const string connectionKey = "SomeConnectionKey";
//                
//                m_NetworkService.Connect(hostAddress, hostPort, connectionKey);
//                _logService.Log("client net manager started");
//            }
//            else
//            {
//                _logService.LogError("could not start client net manager");
//            }
//        }
//
//        public void Execute()
//        {
//            var routes = m_NetworkService.Routes;
//            var clientNetManager = m_NetworkService.ClientNetManager;
//            
//            if (clientNetManager == null) return;
//            if (!clientNetManager.IsRunning) return;
//            
//            clientNetManager.PollEvents();
//    
////            routes.SyncFromServer();
////            routes.SyncToServer();
//
//            Thread.Sleep(15);
//        }
//
//        public void TearDown()
//        {
//            var clientNetManager = m_NetworkService.ClientNetManager;
//            
//            if (clientNetManager == null) return;
//            if (!clientNetManager.IsRunning) return;
//            
//            clientNetManager.Stop();
//            _logService.Log("client net manager stopped");
//        }
//    }
//}