import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { DatePipe } from '@angular/common';
import { AuthService } from '../../core/auth/auth.service';
import { UsersService, UserRow, RoleOption, CreateUserRequest, usersError } from './users.service';

@Component({selector:'app-users', standalone:true, imports:[ReactiveFormsModule,DatePipe], templateUrl:'./users.html', styleUrl:'./users.scss'})
export class Users {
  private readonly api=inject(UsersService);
  private readonly auth=inject(AuthService);
  private readonly fb=inject(FormBuilder).nonNullable;
  private readonly destroy=inject(DestroyRef);
  readonly roles=signal<RoleOption[]>([]);
  readonly rows=signal<UserRow[]>([]);
  readonly total=signal<number|null>(null);
  readonly page=signal(1);
  readonly pageSize=10;
  readonly busy=signal(false);
  readonly saving=signal(false);
  readonly error=signal('');
  readonly roleError=signal('');
  readonly formError=signal('');
  readonly success=signal('');
  readonly modal=signal<'create'|'details'|null>(null);
  readonly selected=signal<UserRow|null>(null);
  readonly currentId=computed(()=>this.auth.activeSession()?.user.id);
  readonly filters=this.fb.group({search:'',roleId:'',isActive:'',sortBy:'fullName',sortDir:'asc'});
  readonly form=this.fb.group({fullName:['',[Validators.required,Validators.maxLength(150)]],email:['',[Validators.required,Validators.email,Validators.maxLength(254)]],phoneNumber:['',[Validators.required,Validators.pattern(/^\+?[0-9]+$/),Validators.maxLength(30)]],roleId:['',Validators.required],temporaryPassword:['',[Validators.required,Validators.minLength(8)]],licenceNumber:['',Validators.maxLength(50)],licenceExpiry:['']});
  readonly editRole=this.fb.control('',Validators.required);
  readonly isDriver=signal(false);
  readonly hasNext=computed(()=>this.total()===null ? this.rows().length===this.pageSize : this.page()*this.pageSize < this.total()!);
  private loadId=0;
  constructor(){
    this.form.controls.roleId.valueChanges.pipe(takeUntilDestroyed(this.destroy)).subscribe(id=>this.isDriver.set(this.roles().some(r=>String(r.id)===id&&r.name.toLowerCase()==='driver')));
    this.loadRoles(); this.load();
  }
  loadRoles(){this.roleError.set('');this.api.roles().pipe(takeUntilDestroyed(this.destroy)).subscribe({next:r=>this.roles.set(r),error:e=>this.roleError.set(usersError(e))});}
  load(){
    const requestId=++this.loadId; this.busy.set(true);this.error.set('');
    this.api.list({page:this.page(),pageSize:this.pageSize,...this.filters.getRawValue()}).pipe(takeUntilDestroyed(this.destroy)).subscribe({next:p=>{if(requestId!==this.loadId)return;this.rows.set(p.items);this.total.set(p.totalCount);this.busy.set(false);},error:e=>{if(requestId!==this.loadId)return;this.rows.set([]);this.total.set(null);this.busy.set(false);this.error.set(usersError(e));}});
  }
  apply(){this.page.set(1);this.load();}
  reset(){this.filters.reset({search:'',roleId:'',isActive:'',sortBy:'fullName',sortDir:'asc'});this.apply();}
  move(delta:number){if(this.busy()||this.page()+delta<1||(delta>0&&!this.hasNext()))return;this.page.update(p=>p+delta);this.load();}
  roleName(user:UserRow){return user.role||this.roles().find(r=>r.id===user.roleId)?.name||'Unknown';}
  initials(name:string){return name.trim().split(/\s+/).slice(0,2).map(s=>s[0]?.toUpperCase()||'').join('');}
  openCreate(){this.form.reset({fullName:'',email:'',phoneNumber:'',roleId:'',temporaryPassword:'',licenceNumber:'',licenceExpiry:''});this.formError.set('');this.modal.set('create');}
  openDetails(user:UserRow){this.formError.set('');this.selected.set(user);this.editRole.setValue(String(user.roleId??this.roles().find(r=>r.name.toLowerCase()===user.role.toLowerCase())?.id??''));this.modal.set('details');this.api.get(user.id).pipe(takeUntilDestroyed(this.destroy)).subscribe({next:u=>{if(this.modal()==='details'&&this.selected()?.id===u.id){this.selected.set(u);this.editRole.setValue(String(u.roleId??this.roles().find(r=>r.name.toLowerCase()===u.role.toLowerCase())?.id??''));}},error:e=>{if(this.modal()==='details'&&this.selected()?.id===user.id)this.formError.set(usersError(e));}});}
  close(){if(this.saving())return;this.modal.set(null);this.selected.set(null);this.form.reset();this.formError.set('');}
  create(){
    if(this.saving())return;this.form.markAllAsTouched();this.formError.set('');if(this.form.invalid)return;
    const v=this.form.getRawValue();const roleId=Number(v.roleId);
    if(!this.roles().some(r=>r.id===roleId)){this.formError.set('Select a valid role.');return;}
    if(!v.fullName.trim()){this.formError.set('Enter a full name.');return;}
    const request:CreateUserRequest={fullName:v.fullName.trim(),email:v.email.trim(),phoneNumber:v.phoneNumber.trim(),roleId,temporaryPassword:v.temporaryPassword};
    
     
    this.saving.set(true);this.api.create(request).pipe(takeUntilDestroyed(this.destroy)).subscribe({next:()=>this.saved('Account created. The user must change their temporary password.'),error:e=>this.failed(e)});
  }
  changeRole(){const u=this.selected();const roleId=Number(this.editRole.value);if(!u||u.id===this.currentId()||this.saving()||!this.roles().some(r=>r.id===roleId))return;if(!window.confirm('Change this user’s role?'))return;this.formError.set('');this.saving.set(true);this.api.changeRole(u.id,roleId).pipe(takeUntilDestroyed(this.destroy)).subscribe({next:()=>this.saved('User role updated.'),error:e=>this.failed(e)});}
  toggleActive(){const u=this.selected();if(!u||u.id===this.currentId()||this.saving())return;if(!window.confirm(`${u.isActive?'Deactivate':'Activate'} ${u.fullName}?`))return;this.formError.set('');this.saving.set(true);this.api.changeActive(u.id,!u.isActive).pipe(takeUntilDestroyed(this.destroy)).subscribe({next:()=>this.saved('Account status updated.'),error:e=>this.failed(e)});}
  private saved(message:string){this.saving.set(false);this.close();this.success.set(message);this.load();}
  private failed(error:unknown){this.saving.set(false);this.formError.set(usersError(error));}
}
