using ChainOfResponsability;

GerenteProjeto gerenteProjeto = new GerenteProjeto();
SupervisorEquipe supervisorEquipe = new SupervisorEquipe();
SetorRH setorRH = new SetorRH();

gerenteProjeto.ProximoAutorizador(supervisorEquipe);
supervisorEquipe.ProximoAutorizador(setorRH);

gerenteProjeto.AutorizarLicenca("Aline", 9);
gerenteProjeto.AutorizarLicenca("Juliana", 14);
gerenteProjeto.AutorizarLicenca("Daniela", 18);
gerenteProjeto.AutorizarLicenca("Lilian", 30);
gerenteProjeto.AutorizarLicenca("Mitie", 50);

Console.ReadKey();