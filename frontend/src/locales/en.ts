import type { LocaleNamespace, LocaleType } from '@/locales/i18n';

const api: LocaleType = {
  theEmailHasAlreadyBeenTaken: 'The email has already been taken.',
  invalidCredentials: 'Invalid login credentials.',
  emailNotVerified: 'Email not verified.',
  emailAlreadyVerified: 'Email already verified.',
  validationError: 'Validation error.'
};

const common: LocaleType = {
  add: 'Add',
  edit: 'Edit',
  delete: 'Delete',
  save: 'Save',
  cancel: 'Cancel',
  name: 'Name',
  status: 'Status',
  actions: 'Actions',
  active: 'Active',
  inactive: 'Inactive',
  confirmDelete: 'Confirm Delete',
  deleteQuestion: 'Are you sure you want to delete {item}?'
};

const inventory: LocaleType = {
  suppliers: 'Suppliers',
  supplierNew: 'New Supplier',
  unitMeasures: 'Units of Measure',
  unitMeasureNew: 'New Unit of Measure',
  stock: 'Stock',
  minStock: 'Minimum Stock',
  price: 'Price',
  unitPrice: 'Unit Price',
  additional: 'Is an additional item?',
  noData: 'No records found.'
};

const snackbar: LocaleType = {
  pleaseFillOutAllRequiredFields: 'Please fill out all required fields.',
  accountCreatedSuccessfully: 'Account created successfully.',
  loginSuccessful: 'Logged in successfully.',
  logoutSuccessful: 'Logged out successfully.',
  sessionExpired: 'Session expired. Please log in again.',
  tokenValidated: 'Token validated successfully.',
  passwordChanged: 'Password changed successfully.',
  profileUpdated: 'Profile updated successfully.',
  featureInDevelopment: 'Feature under development.',
  cartEmpty: 'Your cart is empty.',
  loginRequired: 'You need to be logged in to place an order.',
  reservationInvalidTime: 'Use 24h time (e.g., 22:00). For midnight use 00:00.',
  reservationEndBeforeStart: 'Departure time must be after arrival (e.g., 22:00 → 23:30). To cross midnight, use 00:00 as end.',
  reservationNoTables: 'No tables available for the selected criteria.',
  reservationSelectTable: 'Please select an available table.',
  reservationSuccess: 'Reservation created successfully!',
  orderPlaced: 'Order placed successfully!'
};

const rules: LocaleType = {
  requiredField: 'Required field.',
  invalidEmail: 'Invalid email.',
  differentPasswords: 'Different passwords.'
};

const fields: LocaleType = {
  firstName: 'First Name',
  lastName: 'Last Name',
  phone: 'Phone number',
  email: 'Email',
  password: 'Password',
  reEnterPassword: 'Re-enter password',
  search: 'Search',
  searchResults: 'Search results',
  noResults: 'No results found.',
  submit: 'Submit',
  description: 'Description',
  descriptionOptional: 'Description (Optional)',
  categoryName: 'Category Name',
  image: 'Image',
  price: 'Price',
  promotionalPrice: 'Promotional Price (Optional)',
  category: 'Category',
  ingredients: 'Ingredients',
  quantity: 'Quantity'
};

const theme: LocaleType = {
  enableLightMode: 'Enable Light Mode',
  enableDarkMode: 'Enable Dark Mode'
};

const navigation: LocaleType = {
  home: 'Home',
  menu: 'Menu',
  contact: 'Contact',
  reviews: 'Reviews',
  reservations: 'Reservations',
  checkout: 'Checkout'
};

const actions: LocaleType = {
  login: 'Login',
  signup: 'Sign up',
  editProfile: 'Edit profile',
  logout: 'Logout',
  viewMenu: 'View Menu',
  makeReservation: 'Make a Reservation',
  toggleLanguage: 'Change language'
};

const home: LocaleType = {
  heroTitle: 'Flavor that Connects People',
  heroSubtitle: 'Fresh ingredients, authentic recipes, and a cozy atmosphere. The experience you deserve.',
  heroPrimaryCta: 'View Menu',
  heroSecondaryCta: 'Make a Reservation',
  categoriesTitle: 'Explore Our Categories',
  categoriesSubtitle: 'From classics to contemporary, a journey of flavors.',
  ctaTitle: 'Ready for an Unforgettable Experience?',
  ctaSubtitle: 'Whether for a special dinner or a casual meetup, we guarantee the perfect setting.',
  ctaButton: 'Book your Table'
};

const menu: LocaleType = {
  title: 'Our Menu',
  subtitle: 'Check out our delights and place your order.',
  searchPlaceholder: 'Search by product name...',
  allProducts: 'All Products',
  addToCart: 'Add',
  empty: 'No products found for your search.'
};

const myAccount: LocaleType = {
  title: 'My Account',
  ordersTab: 'My Orders',
  reservationsTab: 'My Reservations'
};

const orderStatus: LocaleType = {
  pending: 'Pending',
  confirmed: 'Confirmed',
  preparing: 'Preparing',
  ready: 'Ready',
  delivered: 'Delivered',
  cancelled: 'Cancelled'
};

const orders: LocaleType = {
  title: 'Order #{id}',
  cancelTitle: 'Cancel Order',
  cancelQuestion: 'Are you sure you want to cancel order #{id}?',
  cancelIrreversible: 'This action cannot be undone.',
  keep: 'Keep Order',
  confirmCancel: 'Yes, Cancel',
  placedAt: 'Placed at',
  empty: 'You have not placed any orders yet.',
  cancelled: 'Order cancelled successfully!',
  statusUpdated: 'Status updated!'
};

const accountSettings: LocaleType = {
  title: 'Account Settings'
};

const addresses: LocaleType = {
  title: 'My Addresses',
  new: 'New Address',
  edit: 'Edit Address',
  subtitle: 'My Addresses',
  empty: 'You have not added any addresses yet.',
  street: 'Street',
  number: 'Number',
  complement: 'Complement (Optional)',
  neighborhood: 'Neighborhood',
  city: 'City',
  state: 'State (UF)',
  zipcode: 'Zip Code',
  cancel: 'Cancel',
  save: 'Save Address',
  deleteConfirm: 'Are you sure you want to delete this address?'
};

const adminDashboard: LocaleType = {
  title: 'Admin Dashboard',
  subtitle: 'Select an area below to start managing.',
  access: 'Open',
  productsTitle: 'Products & Categories',
  productsDescription: 'Manage the main menu and how items are grouped.',
  ingredientsTitle: 'Ingredients & Suppliers',
  ingredientsDescription: 'Control stock, suppliers, and unit measures.',
  usersTitle: 'Users & Employees',
  usersDescription: 'View customers and define who has admin access.',
  paymentsTitle: 'Payments & Coupons',
  paymentsDescription: 'Set payment methods and create discount coupons.',
  ordersTitle: 'Orders',
  ordersDescription: 'Manage all orders in real time and update statuses.',
  reservationsTitle: 'Reservations & Tables',
  reservationsDescription: 'Manage customer reservations and table setup.'
};

const adminPayments: LocaleType = {
  title: 'Payments & Marketing',
  subtitle: 'Define accepted payment methods and manage discount coupons.',
  tabPaymentTypes: 'Payment Types',
  tabCoupons: 'Coupons'
};

const adminProducts: LocaleType = {
  title: 'Menu Management',
  subtitle: 'Manage products and their categories.',
  tabProducts: 'Products',
  tabCategories: 'Categories',
  noData: 'No products found.',
  saved: 'Product saved successfully!',
  deleted: 'Product deleted successfully!'
};

const adminIngredients: LocaleType = {
  title: 'Inventory Management',
  subtitle: 'Control supplies, suppliers, and units of measure.',
  tabIngredients: 'Ingredients',
  tabSuppliers: 'Suppliers',
  tabUnits: 'Units of Measure',
  tableName: 'Name',
  tableSupplier: 'Supplier',
  tableStock: 'Stock',
  tableUnitPrice: 'Unit Price',
  noData: 'No ingredients found.',
  newIngredient: 'New Ingredient',
  editIngredient: 'Edit Ingredient',
  stockLabel: 'Stock Qty',
  minStockLabel: 'Minimum Stock',
  unitPriceLabel: 'Unit Price',
  supplierLabel: 'Supplier',
  unitMeasureLabel: 'Unit of Measure',
  additionalLabel: 'Is an additional item?',
  newSupplier: 'New Supplier',
  newUnitMeasure: 'New Unit of Measure',
  supplierName: 'Supplier Name',
  unitName: 'Name (e.g., Kilogram)',
  unitAbbreviation: 'Abbreviation (e.g., kg)',
  saved: 'Saved successfully!'
};

const adminOrders: LocaleType = {
  title: 'Orders Management',
  subtitle: 'Track and update the status of all received orders.',
  searchPlaceholder: 'Search by Order ID or Customer Name...',
  tableId: 'Order ID',
  tableCustomer: 'Customer',
  tableDate: 'Date',
  tableTable: 'Table/Type',
  tableTotal: 'Total',
  tableStatus: 'Status',
  tableActions: 'Actions',
  detailsItems: 'Items to Prepare',
  cancelReservation: 'Cancel Reservation',
  cancelQuestion: 'Are you sure you want to cancel reservation #{id}?'
};

const adminUsers: LocaleType = {
  title: 'User and Employee Management',
  subtitle: 'View, edit, and manage permissions for all users in the system.',
  filterAll: 'All',
  filterEmployees: 'Employees only',
  filterCustomers: 'Customers only',
  tableName: 'Name',
  tableEmail: 'Email',
  tableRole: 'Role',
  tableStatus: 'Status',
  tableActions: 'Actions',
  roleEmployee: 'Employee',
  roleCustomer: 'Customer',
  promote: 'Promote',
  viewEditRole: 'View/Edit Role',
  editUserTitle: 'Edit User',
  userActive: 'Active User',
  saveUser: 'Save User',
  promoteTitle: 'Promote to Employee',
  editRoleTitle: 'Edit Employee Role',
  removeRole: 'Remove Role',
  jobTitle: 'Job Title',
  salary: 'Salary',
  hireDate: 'Hire Date',
  workSchedule: 'Work Schedule (e.g., Mon-Fri, 8am-6pm)',
  saveRole: 'Save Role',
  demoteTitle: 'Confirm Action',
  demoteQuestion: 'Are you sure you want to remove the employee role from "{name}"? They will become a regular customer.',
  demote: 'Demote'
};

const adminReservations: LocaleType = {
  title: 'Reservations & Tables',
  subtitle: 'Manage scheduled reservations and table setup.',
  tabReservations: 'Reservations',
  tabTables: 'Tables',
  tableId: 'ID',
  tableCustomer: 'Customer',
  tableTable: 'Table',
  tableDate: 'Date',
  tableTime: 'Time',
  tableStatus: 'Status',
  tableActions: 'Actions',
  editTitle: 'Edit Reservation',
  cancelTitle: 'Cancel Reservation',
  cancelQuestion: 'Are you sure you want to cancel reservation #{id}?'
};

const profile: LocaleType = {
  profileInfo: 'Profile Information',
  fullName: 'Full Name',
  email: 'Email',
  avatar: 'Avatar',
  saveChanges: 'Save Changes',
  changePassword: 'Change Password',
  currentPassword: 'Current Password',
  newPassword: 'New Password',
  confirmNewPassword: 'Confirm New Password'
};

const reservation: LocaleType = {
  title: 'Book your Table',
  lead: 'Fill in the details below to find a table.',
  guestsLabel: 'Number of Guests',
  dateLabel: 'Reservation Date',
  startLabel: 'Arrival Time',
  startHint: '24h format (e.g., 22:00)',
  endLabel: 'Departure Time',
  endHint: '24h format (use 00:00 for midnight)',
  checkAvailability: 'Check Availability',
  availableTitle: 'Available tables found!',
  selectTable: 'Choose your table',
  tableLabel: 'Table {number}',
  tableSubtitle: 'Capacity: {capacity} guests',
  notesLabel: 'Notes (optional)',
  confirm: 'Confirm Reservation',
  empty: 'You have no reservations yet.'
};

const reservationStatus: LocaleType = {
  confirmed: 'Confirmed',
  cancelled: 'Cancelled'
};

const checkout: LocaleType = {
  title: 'Checkout',
  summary: 'Order Summary',
  subtotal: 'Subtotal',
  details: 'Delivery Details',
  orderType: 'Order Type',
  dineIn: 'Dine-in',
  takeout: 'Takeout',
  delivery: 'Delivery',
  selectTable: 'Choose a Table',
  selectAddress: 'Choose Address',
  coupon: 'Coupon Code',
  couponPlaceholder: 'e.g., PROMO10',
  notes: 'Notes (optional)',
  confirm: 'Place Order',
  needTable: 'Please select a table.',
  needAddress: 'Please select an address.'
};

const contact: LocaleType = {
  title: 'Contact Us',
  lead: 'We’d love to hear from you! For questions, suggestions, or reservations, our team is ready to help.',
  addressTitle: 'Our Address',
  addressSubtitle: 'Av. Afonso Pena, 1234 - Centro, Belo Horizonte - MG',
  phoneTitle: 'Phone',
  phoneSubtitle: '(31) 99999-0000',
  emailTitle: 'Email',
  emailSubtitle: 'contact@quickdish.com',
  formTitle: 'Send a Message',
  nameLabel: 'Your Name',
  emailLabel: 'Your Email',
  subjectLabel: 'Subject',
  messageLabel: 'Your Message',
  submit: 'Send Message'
};

const notFound: LocaleType = {
  title: 'Page Not Found',
  description: 'Oops! Looks like you are lost. The page you are looking for does not exist.',
  backHome: 'Back to Home'
};

const reviews: LocaleType = {
  title: 'What Our Customers Say',
  lead: 'Your opinion is very important to us and helps other customers get to know us better.',
  formTitle: 'Leave your review',
  commentLabel: 'Your comment (optional)',
  submit: 'Submit Review',
  empty: 'No reviews yet. Be the first to share yours!',
  loginRequired: 'Please log in to leave a review.',
  submitted: 'Review submitted successfully!',
  ratingRequired: 'Please select a rating from 1 to 5 stars.'
};

const cart: LocaleType = {
  title: 'Your Cart',
  empty: 'Your cart is empty.',
  added: '{name} added to cart!',
  checkout: 'Go to Checkout'
};

const appBar: LocaleType = {
  home: 'Home',
  about: 'About',
  contact: 'Contact',
  reviews: 'Reviews',
  editProfile: 'Edit profile',
  logout: 'Logout'
};

const signUp: LocaleType = {
  signUp: 'Sign-up',
  createAnAccount: 'Create an account',
  agree: 'I agree to the',
  terms: 'terms & conditions',
  orRegisterWith: 'or register with'
};

const login: LocaleType = {
  login: 'Login',
  welcomeBack: 'Welcome back',
  rememberMe: 'Remember me',
  forgotPassword: 'Forgot your password?',
  orLoginWith: 'Or login with'
};

const recover: LocaleType = {
  recoverPassword: 'Recover Password',
  enterEmail: 'Enter your email to reset your password',
  backLogin: 'Back to login',
  sendEmail: 'Send Email',
  enterVerificationCode: 'Enter verification code',
  sentCodeEmail: 'We’ve sent a 6-digit code to your email',
  verifyCode: 'Verify code',
  createNewPassword: 'Create a new password',
  resetAndContinue: 'Reset and continue'
};

const en: LocaleNamespace = {
  api,
  common,
  snackbar,
  rules,
  theme,
  appBar,
  signUp,
  login,
  recover,
  fields,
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
  orderStatus,
  orders,
  profile,
  checkout,
  contact,
  notFound,
  reviews,
  cart,
  adminUsers
};

export default en;
