import { z } from 'zod'

const CYRILLIC_REGEX = /[\u0400-\u04FF]/

export function containsCyrillic(value: string): boolean {
  return CYRILLIC_REGEX.test(value)
}

const emailSchema = z
  .string()
  .trim()
  .min(1, 'Email is required.')
  .max(320, 'Email must be at most 320 characters.')
  .refine((value) => !containsCyrillic(value), {
    message: 'Email cannot contain Cyrillic characters. Check your keyboard layout.',
  })
  .refine((value) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value), {
    message: 'Please enter a valid email address.',
  })

const passwordSchema = z.string().min(1, 'Password is required.')

export const loginSchema = z.object({
  email: emailSchema,
  password: passwordSchema,
})

export const registerSchema = z
  .object({
    name: z
      .string()
      .trim()
      .min(1, 'Name is required.')
      .max(255, 'Name must be at most 255 characters.'),
    email: emailSchema,
    password: passwordSchema,
    confirmPassword: z.string().min(1, 'Please confirm your password.'),
    jobTitle: z.string().trim().max(120, 'Job title must be at most 120 characters.').optional(),
    company: z.string().trim().max(150, 'Company must be at most 150 characters.').optional(),
  })
  .refine((data) => data.password === data.confirmPassword, {
    message: 'Passwords do not match.',
    path: ['confirmPassword'],
  })

export const forgotPasswordSchema = z.object({
  email: emailSchema,
})

export const resetPasswordSchema = z
  .object({
    newPassword: z.string().min(1, 'New password is required.'),
    confirmPassword: z.string().min(1, 'Please confirm your new password.'),
  })
  .refine((data) => data.newPassword === data.confirmPassword, {
    message: 'Passwords do not match.',
    path: ['confirmPassword'],
  })

export type LoginFormValues = z.infer<typeof loginSchema>
export type RegisterFormValues = z.infer<typeof registerSchema>
export type ForgotPasswordFormValues = z.infer<typeof forgotPasswordSchema>
export type ResetPasswordFormValues = z.infer<typeof resetPasswordSchema>
