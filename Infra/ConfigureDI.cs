using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using ServicosApp.Models;
using ServicosDomain;
using ServicosRepository.Base;
using ServicosRepository.Context;
using ServicosService.Base;
using ServicosApp.Cadastros;

namespace ServicosApp.Infra
{
    public static class ConfigureDI
    {
        public static ServiceCollection Services;
        public static IServiceProvider ServiceProvider;

        public static void Configure()
        {
            Services = new ServiceCollection();

            #region Banco de Dados Injeção de Dependência
            var strCon = File.ReadAllText("Config/ConfigDB.txt");
            Services.AddDbContext<MyDBContext>(options => options.UseNpgsql(strCon));
            #endregion

            #region Repositórios Injeção de Dependência
            Services.AddScoped<IBaseRepository<Cliente>, BaseRepository<Cliente>>();
            Services.AddScoped<IBaseRepository<Prestador>, BaseRepository<Prestador>>();
            Services.AddScoped<IBaseRepository<Material>, BaseRepository<Material>>();
            Services.AddScoped<IBaseRepository<Local>, BaseRepository<Local>>();
            Services.AddScoped<IBaseRepository<Equipamento>, BaseRepository<Equipamento>>();
            Services.AddScoped<IBaseRepository<OrdemServico>, BaseRepository<OrdemServico>>();
            Services.AddScoped<IBaseRepository<Servico>, BaseRepository<Servico>>();
            Services.AddScoped<IBaseRepository<MaterialUtilizado>, BaseRepository<MaterialUtilizado>>();
            #endregion

            #region Serviços Injeção de Dependência
            Services.AddScoped<IBaseService<Cliente>, BaseService<Cliente>>();
            Services.AddScoped<IBaseService<Prestador>, BaseService<Prestador>>();
            Services.AddScoped<IBaseService<Material>, BaseService<Material>>();
            Services.AddScoped<IBaseService<Local>, BaseService<Local>>();
            Services.AddScoped<IBaseService<Equipamento>, BaseService<Equipamento>>();
            Services.AddScoped<IBaseService<OrdemServico>, BaseService<OrdemServico>>();
            Services.AddScoped<IBaseService<Servico>, BaseService<Servico>>();
            Services.AddScoped<IBaseService<MaterialUtilizado>, BaseService<MaterialUtilizado>>();
            #endregion

            #region AutoMapper Injeção de Dependência
            var mapperConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<Cliente, ClienteViewModel>().ReverseMap();
                config.CreateMap<Prestador, PrestadorViewModel>().ReverseMap();
                config.CreateMap<Material, MaterialViewModel>().ReverseMap();

                config.CreateMap<Local, LocalViewModel>()
                    .ForMember(dest => dest.ClienteId, opt => opt.MapFrom(src => src.Cliente.Id))
                    .ForMember(dest => dest.ClienteNome, opt => opt.MapFrom(src => src.Cliente.Nome))
                    .ReverseMap();

                config.CreateMap<Equipamento, EquipamentoViewModel>()
                    .ForMember(dest => dest.LocalId, opt => opt.MapFrom(src => src.Local.Id))
                    .ForMember(dest => dest.LocalNome, opt => opt.MapFrom(src => src.Local.Nome))
                    .ReverseMap();

                config.CreateMap<OrdemServico, OrdemServicoViewModel>()
                    .ForMember(dest => dest.ClienteId, opt => opt.MapFrom(src => src.Cliente.Id))
                    .ForMember(dest => dest.ClienteNome, opt => opt.MapFrom(src => src.Cliente.Nome))
                    .ReverseMap();

                config.CreateMap<Servico, ServicoViewModel>()
                    .ForMember(dest => dest.OrdemServicoId, opt => opt.MapFrom(src => src.OrdemServico.Id))
                    .ForMember(dest => dest.NumeroOS, opt => opt.MapFrom(src => src.OrdemServico.NumeroOS))
                    .ForMember(dest => dest.PrestadorId, opt => opt.MapFrom(src => src.Prestador.Id))
                    .ForMember(dest => dest.PrestadorNome, opt => opt.MapFrom(src => src.Prestador.Nome))
                    .ForMember(dest => dest.LocalId, opt => opt.MapFrom(src => src.Local.Id))
                    .ForMember(dest => dest.LocalNome, opt => opt.MapFrom(src => src.Local.Nome))
                    .ForMember(dest => dest.EquipamentoId, opt => opt.MapFrom(src => src.Equipamento != null ? src.Equipamento.Id : (int?)null))
                    .ForMember(dest => dest.EquipamentoIdentificacao, opt => opt.MapFrom(src => src.Equipamento != null ? src.Equipamento.Identificacao : string.Empty))
                    .ReverseMap();

                config.CreateMap<MaterialUtilizado, MaterialUtilizadoViewModel>()
                    .ForMember(dest => dest.ServicoId, opt => opt.MapFrom(src => src.Servico.Id))
                    .ForMember(dest => dest.MaterialId, opt => opt.MapFrom(src => src.Material.Id))
                    .ForMember(dest => dest.MaterialNome, opt => opt.MapFrom(src => src.Material.Nome))
                    .ReverseMap();

                config.CreateMap<Cliente, Cliente>();
                config.CreateMap<Prestador, Prestador>();
                config.CreateMap<Material, Material>();
                config.CreateMap<Local, Local>();
                config.CreateMap<Equipamento, Equipamento>();
                config.CreateMap<OrdemServico, OrdemServico>();
                config.CreateMap<Servico, Servico>();
                config.CreateMap<MaterialUtilizado, MaterialUtilizado>();

            }, NullLoggerFactory.Instance);

            Services.AddSingleton(mapperConfig.CreateMapper());
            #endregion

            #region Injeção de Dependência de Formulários
            Services.AddTransient<CadastroCliente>();
            Services.AddTransient<CadastroPrestador>();
            Services.AddTransient<CadastroMaterial>();
            Services.AddTransient<CadastroLocal>();
            Services.AddTransient<CadastroEquipamento>();
            Services.AddTransient<CadastroOrdemServico>();
            Services.AddTransient<CadastroServico>();
            #endregion

            ServiceProvider = Services.BuildServiceProvider();
        }
    }
}