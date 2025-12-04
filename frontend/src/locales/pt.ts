import type { LocaleNamespace, LocaleType } from '@/locales/i18n';

const api: LocaleType = {
  theEmailHasAlreadyBeenTaken: 'O e-mail já está em uso.',
  invalidCredentials: 'Credenciais inválidas.',
  emailNotVerified: 'E-mail não verificado.',
  emailAlreadyVerified: 'E-mail já verificado.',
  validationError: 'Erro de validação.'
};

const common: LocaleType = {
  add: 'Adicionar',
  edit: 'Editar',
  delete: 'Excluir',
  save: 'Salvar',
  cancel: 'Cancelar',
  name: 'Nome',
  status: 'Status',
  actions: 'Ações',
  active: 'Ativo',
  inactive: 'Inativo',
  confirmDelete: 'Confirmar Exclusão',
  deleteQuestion: 'Tem certeza que deseja excluir {item}?'
};

const inventory: LocaleType = {
  suppliers: 'Fornecedores',
  supplierNew: 'Novo Fornecedor',
  unitMeasures: 'Unidades de Medida',
  unitMeasureNew: 'Nova Unidade de Medida',
  stock: 'Estoque',
  minStock: 'Estoque Mínimo',
  price: 'Preço',
  unitPrice: 'Preço Unitário',
  additional: 'É um item adicional?',
  noData: 'Nenhum registro encontrado.'
};

const snackbar: LocaleType = {
  pleaseFillOutAllRequiredFields: 'Preencha todos os campos obrigatórios.',
  accountCreatedSuccessfully: 'Conta criada com sucesso.',
  loginSuccessful: 'Login realizado com sucesso.',
  logoutSuccessful: 'Logout realizado com sucesso.',
  sessionExpired: 'Sessão expirada. Faça login novamente.',
  tokenValidated: 'Token validado com sucesso.',
  passwordChanged: 'Senha alterada com sucesso.',
  profileUpdated: 'Perfil atualizado com sucesso.',
  featureInDevelopment: 'Funcionalidade em desenvolvimento.',
  cartEmpty: 'Seu carrinho está vazio.',
  loginRequired: 'Você precisa estar logado para fazer um pedido.',
  reservationInvalidTime: 'Use horário 24h (ex: 22:00). Para meia-noite use 00:00.',
  reservationEndBeforeStart: 'Horário de saída deve ser após a chegada (ex: 22:00 → 23:30). Para cruzar meia-noite, use 00:00 como saída.',
  reservationNoTables: 'Nenhuma mesa disponível para os critérios selecionados.',
  reservationSelectTable: 'Por favor, selecione uma mesa disponível.',
  reservationSuccess: 'Reserva realizada com sucesso!',
  orderPlaced: 'Pedido realizado com sucesso!'
};

const rules: LocaleType = {
  requiredField: 'Campo obrigatório.',
  invalidEmail: 'E-mail inválido.',
  differentPasswords: 'Senhas diferentes.'
};

const fields: LocaleType = {
  firstName: 'Nome',
  lastName: 'Sobrenome',
  phone: 'Telefone',
  email: 'E-mail',
  password: 'Senha',
  reEnterPassword: 'Confirmar senha',
  search: 'Buscar',
  searchResults: 'Resultados da busca',
  noResults: 'Nenhum resultado encontrado.',
  submit: 'Enviar',
  description: 'Descrição',
  descriptionOptional: 'Descrição (Opcional)',
  categoryName: 'Nome da Categoria',
  image: 'Imagem',
  price: 'Preço',
  promotionalPrice: 'Preço Promocional (Opcional)',
  category: 'Categoria',
  ingredients: 'Ingredientes',
  quantity: 'Quantidade'
};

const theme: LocaleType = {
  enableLightMode: 'Ativar modo claro',
  enableDarkMode: 'Ativar modo escuro'
};

const navigation: LocaleType = {
  home: 'Início',
  menu: 'Cardápio',
  contact: 'Contato',
  reviews: 'Avaliações',
  reservations: 'Reservas',
  checkout: 'Checkout'
};

const actions: LocaleType = {
  login: 'Entrar',
  signup: 'Cadastrar',
  editProfile: 'Editar perfil',
  logout: 'Sair',
  viewMenu: 'Ver Cardápio',
  makeReservation: 'Fazer Reserva',
  toggleLanguage: 'Trocar idioma'
};

const home: LocaleType = {
  heroTitle: 'Sabor que Conecta Pessoas',
  heroSubtitle: 'Ingredientes frescos, receitas autênticas e um ambiente acolhedor. A experiência que você merece.',
  heroPrimaryCta: 'Ver Cardápio',
  heroSecondaryCta: 'Fazer Reserva',
  categoriesTitle: 'Explore Nossas Categorias',
  categoriesSubtitle: 'Do clássico ao contemporâneo, uma viagem de sabores.',
  ctaTitle: 'Pronto para uma Experiência Inesquecível?',
  ctaSubtitle: 'Seja para um jantar especial ou um encontro casual, garantimos o ambiente perfeito.',
  ctaButton: 'Reservar sua Mesa'
};

const menu: LocaleType = {
  title: 'Nosso Cardápio',
  subtitle: 'Confira nossas delícias e faça seu pedido.',
  searchPlaceholder: 'Buscar por nome do produto...',
  allProducts: 'Todos os Produtos',
  addToCart: 'Adicionar',
  empty: 'Nenhum produto encontrado para sua busca.'
};

const myAccount: LocaleType = {
  title: 'Minha Conta',
  ordersTab: 'Meus Pedidos',
  reservationsTab: 'Minhas Reservas'
};

const orderStatus: LocaleType = {
  pending: 'Pendente',
  confirmed: 'Confirmado',
  preparing: 'Em Preparo',
  ready: 'Pronto',
  delivered: 'Entregue',
  cancelled: 'Cancelado'
};

const orders: LocaleType = {
  title: 'Pedido #{id}',
  cancelTitle: 'Cancelar Pedido',
  cancelQuestion: 'Tem certeza que deseja cancelar o pedido #{id}?',
  cancelIrreversible: 'Esta ação não pode ser desfeita.',
  keep: 'Manter Pedido',
  confirmCancel: 'Sim, Cancelar',
  placedAt: 'Realizado em',
  empty: 'Você ainda não fez nenhum pedido.',
  cancelled: 'Pedido cancelado com sucesso!',
  statusUpdated: 'Status atualizado!'
};

const accountSettings: LocaleType = {
  title: 'Configurações da Conta'
};

const addresses: LocaleType = {
  title: 'Meus Endereços',
  new: 'Novo Endereço',
  edit: 'Editar Endereço',
  subtitle: 'Meus Endereços',
  empty: 'Você ainda não cadastrou nenhum endereço.',
  street: 'Rua',
  number: 'Número',
  complement: 'Complemento (Opcional)',
  neighborhood: 'Bairro',
  city: 'Cidade',
  state: 'Estado (UF)',
  zipcode: 'CEP',
  cancel: 'Cancelar',
  save: 'Salvar Endereço',
  deleteConfirm: 'Tem certeza que deseja excluir este endereço?'
};

const adminDashboard: LocaleType = {
  title: 'Painel Administrativo',
  subtitle: 'Selecione uma área abaixo para começar a gerenciar.',
  access: 'Acessar',
  productsTitle: 'Produtos e Categorias',
  productsDescription: 'Gerencie o cardápio principal e como os itens são agrupados.',
  ingredientsTitle: 'Ingredientes e Fornecedores',
  ingredientsDescription: 'Controle o estoque, fornecedores e unidades de medida.',
  usersTitle: 'Usuários e Funcionários',
  usersDescription: 'Visualize clientes e defina quem tem acesso administrativo.',
  paymentsTitle: 'Pagamentos e Cupons',
  paymentsDescription: 'Defina os métodos de pagamento e crie cupons de desconto.',
  ordersTitle: 'Pedidos',
  ordersDescription: 'Gerencie todos os pedidos em tempo real e altere seus status.',
  reservationsTitle: 'Reservas e Mesas',
  reservationsDescription: 'Administre as reservas dos clientes e a configuração das mesas.'
};

const adminPayments: LocaleType = {
  title: 'Gestão de Pagamentos e Marketing',
  subtitle: 'Defina os métodos de pagamento aceitos e gerencie os cupons de desconto.',
  tabPaymentTypes: 'Tipos de Pagamento',
  tabCoupons: 'Cupons'
};

const adminProducts: LocaleType = {
  title: 'Gestão de Cardápio',
  subtitle: 'Administre os produtos e suas respectivas categorias.',
  tabProducts: 'Produtos',
  tabCategories: 'Categorias',
  noData: 'Nenhum produto encontrado.',
  saved: 'Produto salvo com sucesso!',
  deleted: 'Produto excluído com sucesso!'
};

const adminIngredients: LocaleType = {
  title: 'Gestão de Estoque',
  subtitle: 'Controle seus insumos, fornecedores e as unidades de medida utilizadas.',
  tabIngredients: 'Ingredientes',
  tabSuppliers: 'Fornecedores',
  tabUnits: 'Unidades de Medida',
  tableName: 'Nome',
  tableSupplier: 'Fornecedor',
  tableStock: 'Estoque',
  tableUnitPrice: 'Preço Unitário',
  noData: 'Nenhum ingrediente encontrado.',
  newIngredient: 'Novo Ingrediente',
  editIngredient: 'Editar Ingrediente',
  stockLabel: 'Qtd. em Estoque',
  minStockLabel: 'Estoque Mínimo',
  unitPriceLabel: 'Preço por Unidade/Kg',
  supplierLabel: 'Fornecedor',
  unitMeasureLabel: 'Unidade de Medida',
  additionalLabel: 'É um item adicional?',
  newSupplier: 'Novo Fornecedor',
  newUnitMeasure: 'Nova Unidade de Medida',
  supplierName: 'Nome do Fornecedor',
  unitName: 'Nome (ex: Quilograma)',
  unitAbbreviation: 'Abreviação (ex: kg)',
  saved: 'Salvo com sucesso!'
};

const adminOrders: LocaleType = {
  title: 'Gerenciamento de Pedidos',
  subtitle: 'Acompanhe e atualize o status de todos os pedidos recebidos.',
  searchPlaceholder: 'Pesquisar por ID do Pedido ou Nome do Cliente...',
  tableId: 'Pedido ID',
  tableCustomer: 'Cliente',
  tableDate: 'Data',
  tableTable: 'Mesa/Tipo',
  tableTotal: 'Total',
  tableStatus: 'Status',
  tableActions: 'Ações',
  detailsItems: 'Itens para Preparo',
  cancelReservation: 'Cancelar Reserva',
  cancelQuestion: 'Tem certeza que deseja cancelar a reserva #{id}?'
};

const adminReservations: LocaleType = {
  title: 'Gestão de Reservas e Mesas',
  subtitle: 'Administre as reservas agendadas e a configuração das mesas do seu restaurante.',
  tabReservations: 'Reservas',
  tabTables: 'Mesas',
  tableId: 'ID',
  tableCustomer: 'Cliente',
  tableTable: 'Mesa',
  tableDate: 'Data',
  tableTime: 'Horário',
  tableStatus: 'Status',
  tableActions: 'Ações',
  editTitle: 'Editar Reserva',
  cancelTitle: 'Cancelar Reserva',
  cancelQuestion: 'Tem certeza que deseja cancelar a reserva #{id}?'
};

const adminUsers: LocaleType = {
  title: 'Gestão de Usuários e Funcionários',
  subtitle: 'Visualize, edite e gerencie as permissões de todos no sistema.',
  filterAll: 'Todos',
  filterEmployees: 'Apenas Funcionários',
  filterCustomers: 'Apenas Clientes',
  tableName: 'Nome',
  tableEmail: 'Email',
  tableRole: 'Cargo',
  tableStatus: 'Status',
  tableActions: 'Ações',
  roleEmployee: 'Funcionário',
  roleCustomer: 'Cliente',
  promote: 'Promover',
  viewEditRole: 'Ver/Editar Cargo',
  editUserTitle: 'Editar Usuário',
  userActive: 'Usuário Ativo',
  saveUser: 'Salvar Usuário',
  promoteTitle: 'Promover a Funcionário',
  editRoleTitle: 'Editar Cargo do Funcionário',
  removeRole: 'Remover Cargo',
  jobTitle: 'Cargo',
  salary: 'Salário',
  hireDate: 'Data de Contratação',
  workSchedule: 'Jornada de Trabalho (ex: Seg-Sex, 08h-18h)',
  saveRole: 'Salvar Cargo',
  demoteTitle: 'Confirmar Ação',
  demoteQuestion: 'Tem certeza que deseja remover o cargo de funcionário de "{name}"? Ele voltará a ser um cliente comum.',
  demote: 'Rebaixar'
};

const profile: LocaleType = {
  profileInfo: 'Informações do Perfil',
  fullName: 'Nome Completo',
  email: 'E-mail',
  avatar: 'Avatar',
  saveChanges: 'Salvar Alterações',
  changePassword: 'Alterar Senha',
  currentPassword: 'Senha Atual',
  newPassword: 'Nova Senha',
  confirmNewPassword: 'Confirmar Nova Senha'
};

const reservation: LocaleType = {
  title: 'Faça sua Reserva',
  lead: 'Preencha os dados abaixo para encontrar uma mesa.',
  guestsLabel: 'Número de Pessoas',
  dateLabel: 'Data da Reserva',
  startLabel: 'Horário de Chegada',
  startHint: 'Formato 24h (ex: 22:00)',
  endLabel: 'Horário de Saída',
  endHint: 'Formato 24h (use 00:00 para meia-noite)',
  checkAvailability: 'Verificar Disponibilidade',
  availableTitle: 'Mesas disponíveis encontradas!',
  selectTable: 'Selecione sua mesa',
  tableLabel: 'Mesa {number}',
  tableSubtitle: 'Capacidade: {capacity} pessoas',
  notesLabel: 'Observações (opcional)',
  confirm: 'Confirmar Reserva',
  empty: 'Você ainda não fez nenhuma reserva.'
};

const reservationStatus: LocaleType = {
  confirmed: 'Confirmada',
  cancelled: 'Cancelada'
};

const checkout: LocaleType = {
  title: 'Finalizar Pedido',
  summary: 'Resumo do Pedido',
  subtotal: 'Subtotal',
  details: 'Detalhes da Entrega',
  orderType: 'Tipo de Pedido',
  dineIn: 'Consumo Local',
  takeout: 'Retirada',
  delivery: 'Entrega',
  selectTable: 'Selecione a Mesa',
  selectAddress: 'Selecione o Endereço',
  coupon: 'Código do Cupom',
  couponPlaceholder: 'Ex: PROMO10',
  notes: 'Observações (opcional)',
  confirm: 'Confirmar Pedido',
  needTable: 'Por favor, selecione uma mesa.',
  needAddress: 'Por favor, selecione um endereço.'
};

const contact: LocaleType = {
  title: 'Entre em Contato',
  lead: 'Adoraríamos ouvir de você! Seja para tirar dúvidas, dar sugestões ou fazer reservas, nossa equipe está pronta para ajudar.',
  addressTitle: 'Nosso Endereço',
  addressSubtitle: 'Av. Afonso Pena, 1234 - Centro, Belo Horizonte - MG',
  phoneTitle: 'Telefone',
  phoneSubtitle: '(31) 99999-0000',
  emailTitle: 'E-mail',
  emailSubtitle: 'contato@quickdish.com',
  formTitle: 'Envie uma Mensagem',
  nameLabel: 'Seu Nome',
  emailLabel: 'Seu E-mail',
  subjectLabel: 'Assunto',
  messageLabel: 'Sua Mensagem',
  submit: 'Enviar Mensagem'
};

const notFound: LocaleType = {
  title: 'Página Não Encontrada',
  description: 'Oops! Parece que você se perdeu. A página que você procura não existe.',
  backHome: 'Voltar para a página inicial'
};

const reviews: LocaleType = {
  title: 'O que Nossos Clientes Dizem',
  lead: 'A sua opinião é muito importante para nós e ajuda outros clientes a nos conhecerem melhor.',
  formTitle: 'Deixe sua avaliação',
  commentLabel: 'Seu comentário (opcional)',
  submit: 'Enviar Avaliação',
  empty: 'Ainda não há avaliações. Seja o primeiro a deixar a sua!',
  loginRequired: 'Faça login para avaliar.',
  submitted: 'Avaliação enviada com sucesso!',
  ratingRequired: 'Por favor, selecione uma nota de 1 a 5 estrelas.'
};

const cart: LocaleType = {
  title: 'Seu Carrinho',
  empty: 'Seu carrinho está vazio.',
  added: '{name} adicionado ao carrinho!',
  checkout: 'Ir para o Checkout'
};

const en: LocaleNamespace = {
  api,
  common,
  snackbar,
  rules,
  theme,
  navigation,
  actions,
  home,
  reservation,
  reservationStatus,
  menu,
  myAccount,
  accountSettings,
  addresses,
  adminDashboard,
  adminPayments,
  adminProducts,
  adminIngredients,
  adminOrders,
  adminReservations,
  adminUsers,
  orderStatus,
  orders,
  profile,
  checkout,
  contact,
  notFound,
  reviews,
  cart,
  fields
};

export default en;
