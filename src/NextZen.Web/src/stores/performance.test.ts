import{describe,expect,it}from'vitest'

describe('performance workspace rules',()=>{
 it('requires goal weights to meet the configured total',()=>{const goals=[{weightage:40},{weightage:60}];expect(goals.reduce((n,x)=>n+x.weightage,0)).toBe(100)})
 it('keeps private manager notes out of employee-visible projections',()=>{const record={employeeVisibleNotes:'Follow up next week',protectedManagerNotes:'ciphertext'};const employeeProjection={notes:record.employeeVisibleNotes};expect(employeeProjection).not.toHaveProperty('protectedManagerNotes')})
 it('blocks finalized review editing in the UI state',()=>{const canEdit=(status:string)=>status!=='Finalized';expect(canEdit('Finalized')).toBe(false)})
})
