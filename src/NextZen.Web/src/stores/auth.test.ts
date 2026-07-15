import { describe, expect, it } from 'vitest'
import { hasPermission } from './auth'

describe('permission visibility', () => {
  it('allows an assigned permission and rejects an unassigned permission', () => {
    const profile={firstName:'Hana',lastName:'Admin',roles:['HRAdmin'],permissions:['employees.read']}
    expect(hasPermission(profile,'employees.read')).toBe(true)
    expect(hasPermission(profile,'employees.delete')).toBe(false)
  })
  it('allows SuperAdmin across permissions',()=>expect(hasPermission({firstName:'S',lastName:'A',roles:['SuperAdmin'],permissions:[]},'organization.manage')).toBe(true))
  it('keeps attendance administration hidden from self-service users',()=>{const employee={firstName:'E',lastName:'M',roles:['Employee'],permissions:['attendance.self','leave.apply']};expect(hasPermission(employee,'attendance.self')).toBe(true);expect(hasPermission(employee,'attendance.manage')).toBe(false)})
  it('keeps salary, tax, and bank administration hidden from managers by default',()=>{const manager={firstName:'M',lastName:'G',roles:['Manager'],permissions:['reimbursements.approve','loans.approve']};expect(hasPermission(manager,'compensation.read')).toBe(false);expect(hasPermission(manager,'tax.manage')).toBe(false);expect(hasPermission(manager,'bankpayments.read')).toBe(false)})
  it('shows self payslips without granting team payslip access',()=>{const employee={firstName:'E',lastName:'M',roles:['Employee'],permissions:['payroll.payslip.self']};expect(hasPermission(employee,'payroll.payslip.self')).toBe(true);expect(hasPermission(employee,'payroll.payslip.team')).toBe(false)})
  it('does not infer offer compensation access from candidate access',()=>{const recruiter={firstName:'R',lastName:'E',roles:['Manager'],permissions:['candidates.read','interviews.read']};expect(hasPermission(recruiter,'candidates.read')).toBe(true);expect(hasPermission(recruiter,'offers.compensation.read')).toBe(false)})
  it('keeps background checks behind their dedicated permission',()=>{const recruiter={firstName:'R',lastName:'E',roles:['Manager'],permissions:['recruitment.read']};expect(hasPermission(recruiter,'backgroundchecks.read')).toBe(false)})
})
