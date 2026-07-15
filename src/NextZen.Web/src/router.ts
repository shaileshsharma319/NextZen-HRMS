import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from './stores/auth'
import DashboardView from './views/DashboardView.vue'
import LoginView from './views/LoginView.vue'
import OrganizationView from './views/OrganizationView.vue'
import EmployeesView from './views/EmployeesView.vue'
import EmployeeDetailView from './views/EmployeeDetailView.vue'
import AttendanceView from './views/AttendanceView.vue'
import LeaveView from './views/LeaveView.vue'
import ApprovalsView from './views/ApprovalsView.vue'
import TimeAdminView from './views/TimeAdminView.vue'
import PayrollDashboardView from './views/PayrollDashboardView.vue'
import PayrollAdminView from './views/PayrollAdminView.vue'
import PayrollSelfServiceView from './views/PayrollSelfServiceView.vue'
import RecruitmentDashboardView from './views/RecruitmentDashboardView.vue'
import RequisitionsJobsView from './views/RequisitionsJobsView.vue'
import CandidatesPipelineView from './views/CandidatesPipelineView.vue'
import InterviewsOffersView from './views/InterviewsOffersView.vue'
import RecruitmentOnboardingView from './views/RecruitmentOnboardingView.vue'
import CareersView from './views/CareersView.vue'
import PerformanceDashboardView from './views/PerformanceDashboardView.vue'
import PerformanceGoalsReviewsView from './views/PerformanceGoalsReviewsView.vue'
import PerformanceAdminView from './views/PerformanceAdminView.vue'
import PerformanceDevelopmentView from './views/PerformanceDevelopmentView.vue'
import LearningDashboardView from './views/LearningDashboardView.vue'
import LearningCatalogueView from './views/LearningCatalogueView.vue'
import MyLearningView from './views/MyLearningView.vue'
import LearningAdminView from './views/LearningAdminView.vue'
import EnterpriseOperationsView from './views/EnterpriseOperationsView.vue'
import PlatformAdministrationView from './views/PlatformAdministrationView.vue'

const router=createRouter({history:createWebHistory(),routes:[
  {path:'/login',component:LoginView,meta:{public:true,title:'Sign in'}},{path:'/',component:DashboardView,meta:{title:'Overview'}},
  {path:'/organization',component:OrganizationView,meta:{title:'Organization',permission:'organization.read'}},
  {path:'/employees',component:EmployeesView,meta:{title:'Employees',permission:'employees.read'}},
  {path:'/employees/:id',component:EmployeeDetailView,meta:{title:'Employee profile',permission:'employees.read'}},
  {path:'/attendance',component:AttendanceView,meta:{title:'My attendance',permission:'attendance.self'}},
  {path:'/leave',component:LeaveView,meta:{title:'Leave',permission:'leave.self'}},
  {path:'/approvals',component:ApprovalsView,meta:{title:'Approval inbox',permission:'approvals.read'}},
  {path:'/time-admin',component:TimeAdminView,meta:{title:'Time administration',permission:'attendance.manage'}},
  {path:'/payroll',component:PayrollDashboardView,meta:{title:'Payroll dashboard',permission:'payroll.read'}},
  {path:'/payroll/admin',component:PayrollAdminView,meta:{title:'Payroll administration',permission:'payroll.manage'}},
  {path:'/my-payroll',component:PayrollSelfServiceView,meta:{title:'My pay and benefits',permission:'payroll.payslip.self'}},
  {path:'/recruitment',component:RecruitmentDashboardView,meta:{title:'Recruitment dashboard',permission:'recruitment.read'}},
  {path:'/recruitment/planning',component:RequisitionsJobsView,meta:{title:'Requisitions and jobs',permission:'requisitions.read'}},
  {path:'/recruitment/candidates',component:CandidatesPipelineView,meta:{title:'Candidates and pipeline',permission:'candidates.read'}},
  {path:'/recruitment/interviews',component:InterviewsOffersView,meta:{title:'Interviews, assessments and offers',permission:'interviews.read'}},
  {path:'/recruitment/onboarding',component:RecruitmentOnboardingView,meta:{title:'Pre-joining and onboarding',permission:'onboarding.read'}},
  {path:'/performance',component:PerformanceDashboardView,meta:{title:'Performance dashboard',permission:'performance.read'}},
  {path:'/performance/goals-reviews',component:PerformanceGoalsReviewsView,meta:{title:'Goals, competencies and reviews',permission:'performance.goals.self'}},
  {path:'/performance/admin',component:PerformanceAdminView,meta:{title:'Performance administration',permission:'performance.cycles.manage'}},
  {path:'/performance/development',component:PerformanceDevelopmentView,meta:{title:'Feedback and development',permission:'performance.development.self'}},
  {path:'/learning',component:LearningDashboardView,meta:{title:'Learning dashboard',permission:'learning.read'}},
  {path:'/learning/catalogue',component:LearningCatalogueView,meta:{title:'Course catalogue',permission:'learning.catalog.read'}},{path:'/learning/catalogue/:id',component:LearningCatalogueView,meta:{title:'Course details',permission:'learning.catalog.read'}},
  {path:'/learning/my',component:MyLearningView,meta:{title:'My learning',permission:'learning.progress.self'}},{path:'/learning/team',component:MyLearningView,meta:{title:'Team learning',permission:'learning.progress.team'}},{path:'/learning/skills',component:MyLearningView,meta:{title:'Skills profile',permission:'learning.skills.self'}},{path:'/learning/team-skills',component:MyLearningView,meta:{title:'Team skills matrix',permission:'learning.skills.team'}},{path:'/learning/certificates',component:MyLearningView,meta:{title:'Certificates',permission:'learning.certificates.self'}},
  {path:'/learning/admin',component:LearningAdminView,meta:{title:'Course administration',permission:'learning.catalog.manage',section:'courses'}},{path:'/learning/content',component:LearningAdminView,meta:{title:'Content builder',permission:'learning.content.manage',section:'content'}},{path:'/learning/calendar',component:LearningAdminView,meta:{title:'Training calendar',permission:'learning.read',section:'calendar'}},{path:'/learning/sessions',component:LearningAdminView,meta:{title:'Session administration',permission:'learning.manage',section:'sessions'}},{path:'/learning/assignments',component:LearningAdminView,meta:{title:'Learning assignments',permission:'learning.assign',section:'assignments'}},{path:'/learning/assessments',component:LearningAdminView,meta:{title:'Assessments and quizzes',permission:'learning.assessments.read',section:'assessments'}},{path:'/learning/evaluation',component:LearningAdminView,meta:{title:'Assessment evaluation',permission:'learning.assessments.evaluate',section:'evaluation'}},{path:'/learning/certifications',component:LearningAdminView,meta:{title:'Certification management',permission:'learning.certifications.manage',section:'certifications'}},{path:'/learning/paths',component:LearningAdminView,meta:{title:'Learning paths',permission:'learning.paths.read',section:'paths'}},{path:'/learning/requests',component:LearningAdminView,meta:{title:'Training requests',permission:'learning.requests.self',section:'requests'}},{path:'/learning/instructors',component:LearningAdminView,meta:{title:'Instructor management',permission:'learning.instructors.manage',section:'instructors'}},{path:'/learning/vendors',component:LearningAdminView,meta:{title:'Vendor management',permission:'learning.vendors.manage',section:'vendors'}},{path:'/learning/feedback',component:LearningAdminView,meta:{title:'Learning feedback',permission:'learning.feedback.self',section:'feedback'}},{path:'/learning/reports',component:LearningAdminView,meta:{title:'Learning reports',permission:'learning.reports',section:'reports'}},
  {path:'/enterprise/assets',component:EnterpriseOperationsView,meta:{title:'Assets and lifecycle',permission:'assets.read',section:'assets'}},{path:'/enterprise/procurement',component:EnterpriseOperationsView,meta:{title:'Procurement and vendors',permission:'procurement.read',section:'procurement'}},{path:'/enterprise/inventory',component:EnterpriseOperationsView,meta:{title:'Inventory and warehouses',permission:'inventory.read',section:'inventory'}},{path:'/enterprise/facilities',component:EnterpriseOperationsView,meta:{title:'Facilities, rooms and vehicles',permission:'facilities.read',section:'facilities'}},{path:'/enterprise/visitors',component:EnterpriseOperationsView,meta:{title:'Visitor management',permission:'visitors.read',section:'visitors'}},{path:'/enterprise/communications',component:EnterpriseOperationsView,meta:{title:'Announcements and notifications',permission:'announcements.read',section:'announcements'}},{path:'/platform',component:PlatformAdministrationView,meta:{title:'Enterprise administration',permission:'tenants.dashboard'}},{path:'/platform/reports',component:PlatformAdministrationView,meta:{title:'Analytics and reports',permission:'reports.read'}},{path:'/platform/audit',component:PlatformAdministrationView,meta:{title:'Audit explorer',permission:'audit.explore'}},{path:'/platform/settings',component:PlatformAdministrationView,meta:{title:'System settings',permission:'settings.read'}},
  {path:'/careers',component:CareersView,meta:{public:true,title:'Careers'}}]})
router.beforeEach(to=>{const auth=useAuthStore();if(!to.meta.public&&!auth.authenticated)return'/login';if(to.meta.permission&&!auth.can(String(to.meta.permission)))return'/';if(to.path==='/login'&&auth.authenticated)return'/';})
export default router
